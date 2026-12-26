using Application.Common.Models;
using System.Data;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.ReadingPractice.Models;
using Infrastructure.Persistence.Queries;
using Domain.LearningProgress;
using Domain.ReadingPractice;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Infrastructure.Persistence.Repositories;

internal sealed class ReadingPracticeRepository(ApplicationDbContext db) : IReadingPracticeRepository
{
    private IQueryable<ReadingPracticeSession> OwnedSessions(long userId, long profileId) =>
        db.ReadingPracticeSessions.AsNoTracking().Where(session => session.LearningProfileId == profileId &&
            db.LearningProfiles.Any(profile => profile.Id == session.LearningProfileId && profile.UserId == userId && profile.TargetLanguage == session.TargetLanguage));

    public async Task<ReadingPracticeOptionsDto?> GetOptionsAsync(long userId, long profileId, int pageSize, CatalogCursor? cursor, CancellationToken ct)
    {
        var questions = ReadingSources.CurrentQuestionsForProfile(db, userId, profileId);
        var passages = db.ReadingPassages.AsNoTracking().Where(passage => passage.IsPublished);
        if (cursor is not null) passages = passages.Where(passage => passage.SortOrder > cursor.SortOrder ||
            (passage.SortOrder == cursor.SortOrder && passage.Id > cursor.Id));
        var rows = await (
            from profile in db.LearningProfiles.AsNoTracking()
            join language in db.Languages.AsNoTracking() on profile.TargetLanguage equals language.Code
            from passage in passages.Where(passage => passage.LanguageId == language.Id)
                .OrderBy(passage => passage.SortOrder).ThenBy(passage => passage.Id).Take(pageSize + 1).DefaultIfEmpty()
            from text in db.ReadingPassageTranslations.AsNoTracking()
                .Where(text => text.ReadingPassageId == (long?)passage.Id && text.PassageVersion == passage.Version &&
                    (text.Locale == profile.ExplanationLanguage || text.Locale == "en"))
                .OrderBy(text => text.Locale == profile.ExplanationLanguage ? 0 : 1).Take(1).DefaultIfEmpty()
            where profile.Id == profileId && profile.UserId == userId && language.IsEnabled
            orderby passage.SortOrder, passage.Id
            select new
            {
                LanguageId = language.Id, language.Code, profile.ExplanationLanguage,
                PassageId = (long?)passage.Id, PassageCode = passage.Code, NativeTitle = passage.Title,
                Title = text == null ? passage.Title : text.Title, Locale = text == null ? null : text.Locale,
                Count = questions.Count(source => source.Question.ReadingPassageId == passage.Id),
                SortOrder = (int?)passage.SortOrder, Version = (long?)passage.Version
            }).ToListAsync(ct);
        if (rows.Count == 0) return null;
        var items = rows.Where(row => row.PassageId.HasValue).Select(row => new ReadingPracticePassageOptionDto(
            row.PassageId!.Value.ToString(), row.PassageCode, row.NativeTitle, row.Title, row.Locale,
            row.Locale != row.ExplanationLanguage, row.Count, row.SortOrder!.Value, row.Version!.Value)).ToList();
        var hasNext = items.Count > pageSize;
        if (hasNext) items.RemoveAt(items.Count - 1);
        return new(profileId.ToString(), rows[0].LanguageId.ToString(), rows[0].Code, rows[0].ExplanationLanguage,
            items, hasNext ? CatalogCursor.Encode(items[^1].SortOrder, items[^1].Id) : null);
    }

    public Task<ReadingPracticeContext?> GetContextAsync(long userId, long profileId, string passageCode, CancellationToken ct) =>
        (from profile in db.LearningProfiles.AsNoTracking()
         join language in db.Languages.AsNoTracking() on profile.TargetLanguage equals language.Code
         join passage in db.ReadingPassages.AsNoTracking() on language.Id equals passage.LanguageId
         from text in db.ReadingPassageTranslations.AsNoTracking()
             .Where(text => text.ReadingPassageId == passage.Id && text.PassageVersion == passage.Version &&
                 (text.Locale == profile.ExplanationLanguage || text.Locale == "en"))
             .OrderBy(text => text.Locale == profile.ExplanationLanguage ? 0 : 1).Take(1).DefaultIfEmpty()
         where profile.Id == profileId && profile.UserId == userId && language.IsEnabled && passage.IsPublished && passage.Code == passageCode
         select new ReadingPracticeContext(profile, language, passage, text)).SingleOrDefaultAsync(ct);

    public async Task<IReadOnlyList<ReadingPracticeCandidate>> SampleAsync(long passageId, string locale, int count, CancellationToken ct) =>
        await ReadingSources.CurrentQuestions(db, locale).Where(source => source.Question.ReadingPassageId == passageId)
            .OrderBy(source => source.Question.SortOrder).ThenBy(source => source.Question.Id).Take(count)
            .Select(source => new ReadingPracticeCandidate(source.Question, source.Translation)).ToArrayAsync(ct);

    public async Task<ReadingPracticeSession?> FindRequestAsync(long userId, long profileId, Guid requestId,
        string passageCode, long passageVersion, int count, CancellationToken ct)
    {
        var session = await OwnedSessions(userId, profileId).Where(session => session.RequestId == requestId)
            .Include(session => session.Items).AsSingleQuery().SingleOrDefaultAsync(ct);
        if (session is null) return null;
        if (session.PassageCode != passageCode || session.PassageVersion != passageVersion || session.QuestionCount != count)
            throw new ConflictException("This request ID was already used with different practice parameters.");
        return session;
    }

    public async Task<ReadingPracticeSession> CreateAsync(long userId, string passageCode,
        ReadingPracticeSession session, ReadingPassageProgress progress, CancellationToken ct)
    {
        if (session.Version != 1 || session.Status != ReadingPracticeSessionStatus.InProgress ||
            session.Items.Count != session.QuestionCount || session.Items.Any(item => item.AnsweredAt.HasValue) ||
            progress.LearningProfileId != session.LearningProfileId || progress.ReadingPassageId != session.ReadingPassageId ||
            progress.LanguageId != session.LanguageId || progress.TargetLanguage != session.TargetLanguage || progress.Version != 1)
            throw new InvalidOperationException("Only a new complete practice aggregate can be inserted.");
        var items = session.Items.OrderBy(item => item.ReadingQuestionId).ToArray();
        var questionIds = items.Select(item => item.ReadingQuestionId).ToArray();
        var questionVersions = items.Select(item => item.QuestionVersion).ToArray();
        var locales = items.Select(item => item.TranslationLocale).ToArray();
        var translationVersions = items.Select(item => item.TranslationVersion).ToArray();
        var passageLocale = session.TranslationLocale ?? "";
        var passageTranslationVersion = session.TranslationVersion ?? 0;
        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
            var inserted = await db.Database.ExecuteSqlInterpolatedAsync($"""
                WITH passage_source AS MATERIALIZED (
                    SELECT passage.id FROM reading_passages AS passage
                    WHERE passage.id = {session.ReadingPassageId} AND passage.language_id = {session.LanguageId}
                        AND passage.code = {passageCode} AND passage.version = {session.PassageVersion} AND passage.is_published
                    FOR SHARE OF passage
                ), sources AS MATERIALIZED (
                    SELECT question.id
                    FROM unnest({questionIds}::bigint[], {questionVersions}::bigint[], {locales}::text[], {translationVersions}::bigint[])
                        AS expected(question_id, question_version, locale, translation_version)
                    JOIN reading_questions AS question ON question.id = expected.question_id AND question.version = expected.question_version
                        AND question.passage_version = {session.PassageVersion} AND question.is_published
                    JOIN passage_source AS passage ON passage.id = question.reading_passage_id
                    JOIN reading_question_translations AS text ON text.reading_question_id = question.id
                        AND text.question_version = question.version AND text.locale = expected.locale
                        AND text.version = expected.translation_version AND cardinality(text.options) = cardinality(question.options)
                    WHERE text.locale IN ({session.ExplanationLanguage}, 'en')
                    ORDER BY question.id, text.id
                    FOR SHARE OF question, text
                ), passage_translation AS MATERIALIZED (
                    SELECT text.id FROM reading_passage_translations AS text
                    JOIN passage_source AS passage ON passage.id = text.reading_passage_id
                    WHERE text.passage_version = {session.PassageVersion} AND text.locale = {passageLocale}
                        AND text.version = {passageTranslationVersion}
                    FOR SHARE OF text
                )
                INSERT INTO reading_practice_sessions
                    (id, request_id, learning_profile_id, reading_passage_id, language_id, target_language,
                        explanation_language, passage_version, passage_code, native_title, title, body, translated_body,
                        notes, translation_locale, translation_version, question_count, status, version, created_at, updated_at)
                SELECT {session.Id}, {session.RequestId}, profile.id, {session.ReadingPassageId}, language.id,
                    profile.target_language, {session.ExplanationLanguage}, {session.PassageVersion}, {session.PassageCode},
                    {session.NativeTitle}, {session.Title}, {session.Body}, {session.TranslatedBody}, {session.Notes},
                    NULLIF({passageLocale}, ''), NULLIF({passageTranslationVersion}::bigint, 0), {session.QuestionCount},
                    {session.Status.ToString()}, {session.Version}, {session.CreatedAt}, {session.UpdatedAt}
                FROM learning_profiles AS profile
                JOIN languages AS language ON language.code = profile.target_language AND language.is_enabled
                WHERE profile.id = {session.LearningProfileId} AND profile.user_id = {userId}
                    AND profile.target_language = {session.TargetLanguage} AND profile.explanation_language = {session.ExplanationLanguage}
                    AND language.id = {session.LanguageId} AND EXISTS (SELECT 1 FROM passage_source)
                    AND (SELECT count(*) FROM sources) = {session.QuestionCount}
                    AND (({passageTranslationVersion} > 0 AND EXISTS (SELECT 1 FROM passage_translation))
                        OR ({passageTranslationVersion} = 0 AND NOT EXISTS (
                            SELECT 1 FROM reading_passage_translations AS text
                            WHERE text.reading_passage_id = {session.ReadingPassageId} AND text.passage_version = {session.PassageVersion}
                                AND text.locale IN ({session.ExplanationLanguage}, 'en'))))
                FOR SHARE OF profile, language
                ON CONFLICT (learning_profile_id, request_id) DO NOTHING
                """, ct);
            if (inserted == 0)
            {
                await transaction.RollbackAsync(ct);
                return await FindRequestAsync(userId, session.LearningProfileId, session.RequestId, passageCode,
                    session.PassageVersion, session.QuestionCount, ct)
                    ?? throw new ConflictException("The profile or reading content changed. Reload before starting practice.");
            }
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO reading_passage_progress
                    (id, learning_profile_id, reading_passage_id, language_id, target_language,
                        completed_session_count, answered_question_count, correct_answer_count, version, created_at, updated_at)
                VALUES ({progress.Id}, {progress.LearningProfileId}, {progress.ReadingPassageId}, {progress.LanguageId}, {progress.TargetLanguage},
                    0, 0, 0, 1, {progress.CreatedAt}, {progress.UpdatedAt})
                ON CONFLICT (learning_profile_id, target_language, reading_passage_id) DO NOTHING
                """, ct);
            db.ReadingPracticeSessionItems.AddRange(session.Items);
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return session;
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation or PostgresErrorCodes.UniqueViolation })
        { throw new ConflictException("The practice identifiers or source content changed. Reload before retrying."); }
        catch (PostgresException ex) when (ex.SqlState is PostgresErrorCodes.ForeignKeyViolation or PostgresErrorCodes.UniqueViolation)
        { throw new ConflictException("The practice identifiers or source content changed. Reload before retrying."); }
    }

    public Task<ReadingPracticeSession?> FindOwnedAsync(long userId, long profileId, long sessionId, CancellationToken ct) =>
        OwnedSessions(userId, profileId).Where(session => session.Id == sessionId).Include(session => session.Items)
            .AsSingleQuery().SingleOrDefaultAsync(ct);

    public async Task<ReadingPracticeSessionPage> GetPageAsync(long userId, long profileId, string? passageCode,
        ReadingPracticeSessionStatus? status, int pageSize, long? before, CancellationToken ct)
    {
        var query = OwnedSessions(userId, profileId);
        if (passageCode is not null)
            query = query.Where(session => session.PassageCode == passageCode);
        if (status is not null) query = query.Where(session => session.Status == status);
        if (before is { } cursor) query = query.Where(session => session.Id < cursor);
        var items = await query.OrderByDescending(session => session.Id).Take(pageSize + 1)
            .Select(session => new ReadingPracticeSessionSummaryDto(session.Id.ToString(), session.RequestId,
                session.LearningProfileId.ToString(), session.ReadingPassageId.ToString(), session.PassageCode, session.NativeTitle, session.Title, session.LanguageId.ToString(),
                session.TargetLanguage, session.ExplanationLanguage, session.PassageVersion, session.QuestionCount, session.Status,
                session.Items.Count(item => item.AnsweredAt != null),
                session.Items.Count(item => item.SelectedOptionIndex != null && item.SelectedOptionIndex == item.CorrectOptionIndex),
                session.Version, session.CreatedAt, session.UpdatedAt, session.EndedAt, session.ProgressRecordedAt)).ToListAsync(ct);
        if (items.Count == 0 && !await db.LearningProfiles.AnyAsync(profile => profile.Id == profileId && profile.UserId == userId, ct))
            throw new NotFoundException("Learning profile was not found.");
        var hasNext = items.Count > pageSize;
        if (hasNext) items.RemoveAt(items.Count - 1);
        return new ReadingPracticeSessionPage(items, hasNext ? items[^1].Id : null);
    }
    public async Task SaveAnswerAsync(long userId, ReadingPracticeSession session, ReadingPracticeSessionItem item,
        long expectedVersion, CancellationToken ct)
    {
        if (item.SessionId != session.Id) throw new InvalidOperationException("The question must belong to the session.");
        if (session.Version == expectedVersion)
        {
            await CheckCurrentAsync(userId, session, expectedVersion, ct);
            return;
        }
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
        ReadingPassageProgress? progress = null;
        if (session.Status == ReadingPracticeSessionStatus.Completed)
        {
            // Lock this one summary BEFORE root CAS. Concurrent completions of different sessions serialize
            // only for the same profile/passage; each re-reads fresh counters and neither increment is lost.
            progress = await db.ReadingPassageProgress.FromSqlInterpolated($"""
                SELECT progress.* FROM reading_passage_progress AS progress
                WHERE progress.learning_profile_id = {session.LearningProfileId}
                    AND progress.target_language = {session.TargetLanguage} AND progress.reading_passage_id = {session.ReadingPassageId}
                    AND EXISTS (SELECT 1 FROM learning_profiles AS profile WHERE profile.id = progress.learning_profile_id AND profile.user_id = {userId})
                FOR UPDATE OF progress
                """).AsNoTracking().SingleOrDefaultAsync(ct) ?? throw Changed();
            var now = session.UpdatedAt > progress.UpdatedAt ? session.UpdatedAt : progress.UpdatedAt;
            try { progress.RecordCompletedSession(session, now); }
            catch (OverflowException) { throw new ConflictException("The practice counters or version cannot be incremented."); }
        }
        var updated = await OwnedSessions(userId, session.LearningProfileId)
            .Where(x => x.Id == session.Id && x.Version == expectedVersion && x.Status == ReadingPracticeSessionStatus.InProgress)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Status, session.Status).SetProperty(x => x.EndedAt, session.EndedAt)
                .SetProperty(x => x.ProgressRecordedAt, session.ProgressRecordedAt)
                .SetProperty(x => x.Version, session.Version).SetProperty(x => x.UpdatedAt, session.UpdatedAt), ct);
        if (updated != 1) throw Changed();
        var answered = await db.ReadingPracticeSessionItems
            .Where(x => x.Id == item.Id && x.SessionId == session.Id && x.Version == 1 && x.SelectedOptionIndex == null)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.SelectedOptionIndex, item.SelectedOptionIndex).SetProperty(x => x.AnsweredAt, item.AnsweredAt)
                .SetProperty(x => x.Version, item.Version).SetProperty(x => x.UpdatedAt, item.UpdatedAt), ct);
        if (answered != 1) throw Changed();
        if (progress is not null)
        {
            var saved = await db.ReadingPassageProgress.Where(x => x.Id == progress.Id && x.Version == progress.Version - 1)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.CompletedSessionCount, progress.CompletedSessionCount)
                    .SetProperty(x => x.AnsweredQuestionCount, progress.AnsweredQuestionCount)
                    .SetProperty(x => x.CorrectAnswerCount, progress.CorrectAnswerCount)
                    .SetProperty(x => x.LastPracticedAt, progress.LastPracticedAt)
                    .SetProperty(x => x.Version, progress.Version).SetProperty(x => x.UpdatedAt, progress.UpdatedAt), ct);
            if (saved != 1) throw Changed();
        }
        await transaction.CommitAsync(ct);
    }

    public async Task SaveAbandonAsync(long userId, ReadingPracticeSession session, long expectedVersion, CancellationToken ct)
    {
        if (session.Version == expectedVersion)
        {
            await CheckCurrentAsync(userId, session, expectedVersion, ct);
            return;
        }
        // Only one row changes: a single conditional UPDATE is already atomic.
        var updated = await OwnedSessions(userId, session.LearningProfileId)
            .Where(x => x.Id == session.Id && x.Version == expectedVersion && x.Status == ReadingPracticeSessionStatus.InProgress)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Status, session.Status).SetProperty(x => x.EndedAt, session.EndedAt)
                .SetProperty(x => x.Version, session.Version).SetProperty(x => x.UpdatedAt, session.UpdatedAt), ct);
        if (updated != 1) throw Changed();
    }

    private async Task CheckCurrentAsync(long userId, ReadingPracticeSession session, long expectedVersion, CancellationToken ct)
    {
        if (!await OwnedSessions(userId, session.LearningProfileId)
                .AnyAsync(x => x.Id == session.Id && x.Version == expectedVersion && x.Status == session.Status, ct))
            throw Changed();
    }

    private static ConflictException Changed() => new("The practice session changed. Reload it before retrying.");
}
