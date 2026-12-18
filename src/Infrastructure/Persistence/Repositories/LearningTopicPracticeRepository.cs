using System.Data;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.LearningTopicPractice.Models;
using CatalogCandidate = Application.LearningTopics.Models.LearningTopicPracticeCandidate;
using Domain.LearningProgress;
using Domain.LearningTopicPractice;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Infrastructure.Persistence.Repositories;

internal sealed class LearningTopicPracticeRepository(ApplicationDbContext db) : ILearningTopicPracticeRepository
{
    private IQueryable<LearningTopicPracticeSession> OwnedSessions(long userId, long profileId) =>
        db.LearningTopicPracticeSessions.AsNoTracking().Where(session => session.LearningProfileId == profileId &&
            db.LearningProfiles.Any(profile => profile.Id == session.LearningProfileId && profile.UserId == userId && profile.TargetLanguage == session.TargetLanguage));

    private IQueryable<CatalogCandidate> Candidates(long topicId) =>
        from item in db.LearningTopicItems.AsNoTracking()
        join entry in db.VocabularyEntries.AsNoTracking() on item.VocabularyEntryId equals entry.Id
        where item.LearningTopicId == topicId && entry.IsPublished
        select new CatalogCandidate { Item = item, Entry = entry };

    public async Task<LearningTopicPracticeOptionsDto?> GetOptionsAsync(long userId, long profileId, CancellationToken ct)
    {
        var rows = await (
            from profile in db.LearningProfiles.AsNoTracking()
            join language in db.Languages.AsNoTracking() on profile.TargetLanguage equals language.Code
            from topic in db.LearningTopics.AsNoTracking()
                .Where(topic => topic.LanguageId == language.Id && topic.IsPublished).DefaultIfEmpty()
            from name in db.LearningTopicTranslations.AsNoTracking()
                .Where(name => name.LearningTopicId == (long?)topic.Id && (name.Locale == profile.ExplanationLanguage || name.Locale == "en"))
                .OrderBy(name => name.Locale == profile.ExplanationLanguage ? 0 : 1).Take(1).DefaultIfEmpty()
            where profile.Id == profileId && profile.UserId == userId && language.IsEnabled
            orderby topic.SortOrder, topic.Id
            select new
            {
                LanguageId = language.Id, language.Code, profile.ExplanationLanguage,
                TopicId = (long?)topic.Id, TopicCode = topic.Code, SortOrder = (int?)topic.SortOrder,
                Name = name == null ? topic.NativeName : name.Name, Locale = name == null ? null : name.Locale,
                Count = db.LearningTopicItems.Count(item => item.LearningTopicId == topic.Id &&
                    db.VocabularyEntries.Any(entry => entry.Id == item.VocabularyEntryId && entry.IsPublished))
            }).ToListAsync(ct);
        if (rows.Count == 0) return null;
        return new(profileId.ToString(), rows[0].LanguageId.ToString(), rows[0].Code, rows[0].ExplanationLanguage,
            rows.Where(row => row.TopicId.HasValue).Select(row => new LearningTopicPracticeTopicOptionDto(
                row.TopicId!.Value.ToString(), row.TopicCode, row.Name, row.Locale,
                row.Locale != row.ExplanationLanguage, row.Count, row.SortOrder!.Value)).ToArray());
    }

    public Task<LearningTopicPracticeContext?> GetContextAsync(long userId, long profileId, string topicCode, CancellationToken ct) =>
        (from profile in db.LearningProfiles.AsNoTracking()
         join language in db.Languages.AsNoTracking() on profile.TargetLanguage equals language.Code
         join topic in db.LearningTopics.AsNoTracking() on language.Id equals topic.LanguageId
         where profile.Id == profileId && profile.UserId == userId && language.IsEnabled && topic.IsPublished && topic.Code == topicCode
         select new LearningTopicPracticeContext(profile, language, topic)).SingleOrDefaultAsync(ct);

    public async Task<IReadOnlyList<LearningTopicPracticeCandidate>> SampleAsync(long topicId, int count, CancellationToken ct)
    {
        // One bounded SQL query: sample roots first, then at most three distractors per root.
        // Correlated filtering excludes ALL accepted aliases, not just the primary reading.
        var candidates = Candidates(topicId);
        var rows = await (
            from question in candidates.OrderBy(_ => EF.Functions.Random()).Take(count)
            from distractor in candidates.Where(other =>
                (other.Entry.Reading ?? other.Entry.Term).ToLower() != (question.Entry.Reading ?? question.Entry.Term).ToLower() &&
                !question.Item.AcceptedAnswers.Any(answer => answer.ToLower() == (other.Entry.Reading ?? other.Entry.Term).ToLower()))
                .OrderBy(_ => EF.Functions.Random()).Take(3).DefaultIfEmpty()
            select new { question.Item, question.Entry, Distractor = distractor == null ? null : distractor.Entry.Reading ?? distractor.Entry.Term }
        ).ToListAsync(ct);
        if (rows.Any(row => row.Distractor == null))
            throw new RequestValidationException("This topic has insufficient distinct readings for multiple-choice practice.");
        return rows.GroupBy(row => row.Item.Id).Select(group => new LearningTopicPracticeCandidate(
            group.First().Item, group.First().Entry, group.Select(row => row.Distractor!).ToArray())).ToArray();
    }

    public async Task<LearningTopicPracticeSession?> FindRequestAsync(long userId, long profileId, Guid requestId,
        string topicCode, int count, CancellationToken ct)
    {
        // Entity projection retains Include; the code match is read in the same SQL, including unpublished topics.
        var result = await OwnedSessions(userId, profileId).Where(session => session.RequestId == requestId)
            .Include(session => session.Items).AsSingleQuery()
            .Select(session => new { Session = session, Matches = db.LearningTopics.Any(topic => topic.Id == session.LearningTopicId && topic.Code == topicCode) })
            .SingleOrDefaultAsync(ct);
        if (result is null) return null;
        if (!result.Matches || result.Session.QuestionCount != count)
            throw new ConflictException("This request ID was already used with different practice parameters.");
        return result.Session;
    }

    public async Task<LearningTopicPracticeSession> CreateAsync(long userId, string topicCode,
        LearningTopicPracticeSession session, LearningTopicProgress progress, CancellationToken ct)
    {
        if (session.Version != 1 || session.Items.Count != session.QuestionCount || session.Items.Any(item => item.AnsweredAt.HasValue) ||
            progress.LearningProfileId != session.LearningProfileId || progress.LearningTopicId != session.LearningTopicId || progress.Version != 1)
            throw new InvalidOperationException("Only a new complete practice aggregate can be inserted.");
        var items = session.Items.OrderBy(item => item.LearningTopicItemId).ToArray();
        var itemIds = items.Select(item => item.LearningTopicItemId).ToArray();
        var itemVersions = items.Select(item => item.TopicItemVersion).ToArray();
        var entryIds = items.Select(item => item.VocabularyEntryId).ToArray();
        var entryVersions = items.Select(item => item.VocabularyVersion).ToArray();
        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
            var inserted = await db.Database.ExecuteSqlInterpolatedAsync($"""
                WITH sources AS MATERIALIZED (
                    SELECT item.id
                    FROM unnest({itemIds}::bigint[], {itemVersions}::bigint[], {entryIds}::bigint[], {entryVersions}::bigint[])
                        AS expected(item_id, item_version, entry_id, entry_version)
                    JOIN learning_topic_items AS item ON item.id = expected.item_id AND item.version = expected.item_version
                        AND item.vocabulary_entry_id = expected.entry_id
                    JOIN learning_topics AS topic ON topic.id = item.learning_topic_id AND topic.id = {session.LearningTopicId}
                        AND topic.version = {session.TopicVersion} AND topic.language_id = {session.LanguageId} AND topic.is_published
                    JOIN vocabulary_entries AS entry ON entry.id = item.vocabulary_entry_id AND entry.version = expected.entry_version
                        AND entry.language_id = topic.language_id AND entry.is_published
                    ORDER BY entry.id, item.id
                    FOR SHARE OF item, topic, entry
                )
                INSERT INTO learning_topic_practice_sessions
                    (id, request_id, learning_profile_id, learning_topic_id, language_id, target_language,
                        explanation_language, topic_version, question_count, status, version, created_at, updated_at)
                SELECT {session.Id}, {session.RequestId}, profile.id, {session.LearningTopicId}, language.id,
                    profile.target_language, {session.ExplanationLanguage}, {session.TopicVersion}, {session.QuestionCount},
                    {session.Status.ToString()}, {session.Version}, {session.CreatedAt}, {session.UpdatedAt}
                FROM learning_profiles AS profile
                JOIN languages AS language ON language.code = profile.target_language AND language.is_enabled
                WHERE profile.id = {session.LearningProfileId} AND profile.user_id = {userId}
                    AND profile.target_language = {session.TargetLanguage} AND profile.explanation_language = {session.ExplanationLanguage}
                    AND language.id = {session.LanguageId} AND (SELECT count(*) FROM sources) = {session.QuestionCount}
                FOR SHARE OF profile, language
                ON CONFLICT (learning_profile_id, request_id) DO NOTHING
                """, ct);
            if (inserted == 0)
            {
                await transaction.RollbackAsync(ct);
                return await FindRequestAsync(userId, session.LearningProfileId, session.RequestId, topicCode, session.QuestionCount, ct)
                    ?? throw new ConflictException("The profile or learning content changed. Reload practice options before retrying.");
            }
            // Initialize once; concurrent starts share the existing row without resetting its counters.
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO learning_topic_progress
                    (id, learning_profile_id, learning_topic_id, language_id, target_language,
                        completed_session_count, answered_question_count, correct_answer_count, version, created_at, updated_at)
                VALUES ({progress.Id}, {progress.LearningProfileId}, {progress.LearningTopicId}, {progress.LanguageId}, {progress.TargetLanguage},
                    0, 0, 0, 1, {progress.CreatedAt}, {progress.UpdatedAt})
                ON CONFLICT (learning_profile_id, target_language, learning_topic_id) DO NOTHING
                """, ct);
            db.LearningTopicPracticeSessionItems.AddRange(session.Items);
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return session;
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation or PostgresErrorCodes.UniqueViolation })
        { throw new ConflictException("The practice identifiers or source content changed. Reload before retrying."); }
        catch (PostgresException ex) when (ex.SqlState is PostgresErrorCodes.ForeignKeyViolation or PostgresErrorCodes.UniqueViolation)
        { throw new ConflictException("The practice identifiers or source content changed. Reload before retrying."); }
    }
    public Task<LearningTopicPracticeSession?> FindOwnedAsync(long userId, long profileId, long sessionId, CancellationToken ct) =>
        OwnedSessions(userId, profileId).Where(session => session.Id == sessionId).Include(session => session.Items)
            .AsSingleQuery().SingleOrDefaultAsync(ct);

    public async Task<LearningTopicPracticeSessionPage> GetPageAsync(long userId, long profileId, string? topicCode,
        LearningTopicPracticeSessionStatus? status, int pageSize, long? before, CancellationToken ct)
    {
        var query = OwnedSessions(userId, profileId);
        if (topicCode is not null)
            query = query.Where(session => db.LearningTopics.Any(topic => topic.Id == session.LearningTopicId && topic.Code == topicCode));
        if (status is not null) query = query.Where(session => session.Status == status);
        if (before is { } cursor) query = query.Where(session => session.Id < cursor);
        var items = await query.OrderByDescending(session => session.Id).Take(pageSize + 1)
            .Select(session => new LearningTopicPracticeSessionSummaryDto(session.Id.ToString(), session.RequestId,
                session.LearningProfileId.ToString(), session.LearningTopicId.ToString(), session.LanguageId.ToString(),
                session.TargetLanguage, session.ExplanationLanguage, session.TopicVersion, session.QuestionCount, session.Status,
                session.Items.Count(item => item.AnsweredAt != null),
                session.Items.Count(item => item.SelectedOptionIndex != null && item.SelectedOptionIndex == item.CorrectOptionIndex),
                session.Version, session.CreatedAt, session.UpdatedAt, session.EndedAt, session.ProgressRecordedAt)).ToListAsync(ct);
        if (items.Count == 0 && !await db.LearningProfiles.AnyAsync(profile => profile.Id == profileId && profile.UserId == userId, ct))
            throw new NotFoundException("Learning profile was not found.");
        var hasNext = items.Count > pageSize;
        if (hasNext) items.RemoveAt(items.Count - 1);
        return new LearningTopicPracticeSessionPage(items, hasNext ? items[^1].Id : null);
    }
    public async Task SaveAnswerAsync(long userId, LearningTopicPracticeSession session, LearningTopicPracticeSessionItem item,
        long expectedVersion, CancellationToken ct)
    {
        if (item.SessionId != session.Id) throw new InvalidOperationException("The question must belong to the session.");
        if (session.Version == expectedVersion)
        {
            await CheckCurrentAsync(userId, session, expectedVersion, ct);
            return;
        }
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
        LearningTopicProgress? progress = null;
        if (session.Status == LearningTopicPracticeSessionStatus.Completed)
        {
            // Lock this one summary BEFORE root CAS. Concurrent completions of different sessions serialize
            // only for the same profile/topic; each re-reads fresh counters and neither increment is lost.
            progress = await db.LearningTopicProgress.FromSqlInterpolated($"""
                SELECT progress.* FROM learning_topic_progress AS progress
                WHERE progress.learning_profile_id = {session.LearningProfileId}
                    AND progress.target_language = {session.TargetLanguage} AND progress.learning_topic_id = {session.LearningTopicId}
                    AND EXISTS (SELECT 1 FROM learning_profiles AS profile WHERE profile.id = progress.learning_profile_id AND profile.user_id = {userId})
                FOR UPDATE OF progress
                """).AsNoTracking().SingleOrDefaultAsync(ct) ?? throw Changed();
            var now = session.UpdatedAt > progress.UpdatedAt ? session.UpdatedAt : progress.UpdatedAt;
            try { progress.RecordCompletedSession(session, now); }
            catch (OverflowException) { throw new ConflictException("The practice counters or version cannot be incremented."); }
        }
        var updated = await OwnedSessions(userId, session.LearningProfileId)
            .Where(x => x.Id == session.Id && x.Version == expectedVersion && x.Status == LearningTopicPracticeSessionStatus.InProgress)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Status, session.Status).SetProperty(x => x.EndedAt, session.EndedAt)
                .SetProperty(x => x.ProgressRecordedAt, session.ProgressRecordedAt)
                .SetProperty(x => x.Version, session.Version).SetProperty(x => x.UpdatedAt, session.UpdatedAt), ct);
        if (updated != 1) throw Changed();
        var answered = await db.LearningTopicPracticeSessionItems
            .Where(x => x.Id == item.Id && x.SessionId == session.Id && x.Version == 1 && x.SelectedOptionIndex == null)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.SelectedOptionIndex, item.SelectedOptionIndex).SetProperty(x => x.AnsweredAt, item.AnsweredAt)
                .SetProperty(x => x.Version, item.Version).SetProperty(x => x.UpdatedAt, item.UpdatedAt), ct);
        if (answered != 1) throw Changed();
        if (progress is not null)
        {
            var saved = await db.LearningTopicProgress.Where(x => x.Id == progress.Id && x.Version == progress.Version - 1)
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

    public async Task SaveAbandonAsync(long userId, LearningTopicPracticeSession session, long expectedVersion, CancellationToken ct)
    {
        if (session.Version == expectedVersion)
        {
            await CheckCurrentAsync(userId, session, expectedVersion, ct);
            return;
        }
        // Only one row changes: a single conditional UPDATE is already atomic.
        var updated = await OwnedSessions(userId, session.LearningProfileId)
            .Where(x => x.Id == session.Id && x.Version == expectedVersion && x.Status == LearningTopicPracticeSessionStatus.InProgress)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Status, session.Status).SetProperty(x => x.EndedAt, session.EndedAt)
                .SetProperty(x => x.Version, session.Version).SetProperty(x => x.UpdatedAt, session.UpdatedAt), ct);
        if (updated != 1) throw Changed();
    }

    private async Task CheckCurrentAsync(long userId, LearningTopicPracticeSession session, long expectedVersion, CancellationToken ct)
    {
        if (!await OwnedSessions(userId, session.LearningProfileId)
                .AnyAsync(x => x.Id == session.Id && x.Version == expectedVersion && x.Status == session.Status, ct))
            throw Changed();
    }

    private static ConflictException Changed() => new("The practice session changed. Reload it before retrying.");
}
