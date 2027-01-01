using System.Data;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Curriculum.Models;
using Application.LearningLessons.Models;
using Domain.LearningLessons;
using Domain.LearningProgress;
using Infrastructure.Persistence.Queries;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Infrastructure.Persistence.Repositories;

internal sealed partial class LearningLessonRepository(ApplicationDbContext db) : ILearningLessonRepository
{
    private IQueryable<LearningLessonSession> Owned(long userId, long profileId) => db.LearningLessonSessions.AsNoTracking()
        .Where(row => row.LearningProfileId == profileId && db.LearningProfiles.Any(profile => profile.Id == row.LearningProfileId &&
            profile.UserId == userId && profile.TargetLanguage == row.TargetLanguage));

    public Task<LearningLessonSession?> FindOwnedAsync(long userId, long profileId, long sessionId, CancellationToken ct) =>
        Owned(userId, profileId).Include(row => row.Items).AsSingleQuery().SingleOrDefaultAsync(row => row.Id == sessionId, ct);

    public Task<LearningLessonSession?> FindRequestAsync(long userId, long profileId, Guid requestId, CancellationToken ct) =>
        Owned(userId, profileId).Include(row => row.Items).AsSingleQuery().SingleOrDefaultAsync(row => row.RequestId == requestId, ct);

    public async Task<LearningLessonPlan?> GetPlanAsync(long userId, long profileId, long lessonId, string? locale, CancellationToken ct)
    {
        await using var transaction = db.Database.CurrentTransaction is null
            ? await db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, ct) : null;
        var rows = await (
            from profile in db.LearningProfiles.AsNoTracking()
            join language in db.Languages.AsNoTracking() on profile.TargetLanguage equals language.Code
            join course in db.LearningCourses.AsNoTracking() on language.Id equals course.LanguageId
            join unit in db.LearningUnits.AsNoTracking() on course.Id equals unit.LearningCourseId
            join lesson in db.LearningLessons.AsNoTracking() on unit.Id equals lesson.LearningUnitId
            from translation in db.LearningLessonTranslations.AsNoTracking().Where(text => text.LearningLessonId == lesson.Id &&
                text.LessonVersion == lesson.Version && (text.Locale == (locale ?? profile.ExplanationLanguage) || text.Locale == "en"))
                .OrderBy(text => text.Locale == (locale ?? profile.ExplanationLanguage) ? 0 : 1).Take(1).DefaultIfEmpty()
            from activity in db.LearningLessonActivities.AsNoTracking().Where(activity => activity.LearningLessonId == lesson.Id &&
                activity.LanguageId == language.Id && activity.IsPublished).OrderBy(activity => activity.SortOrder).ThenBy(activity => activity.Id)
                .Take(LearningLessonSession.MaxActivities + 1).DefaultIfEmpty()
            where profile.Id == profileId && profile.UserId == userId && lesson.Id == lessonId && language.IsEnabled &&
                course.IsPublished && unit.IsPublished && lesson.IsPublished
            select new { Profile = profile, Language = language, Course = course, Unit = unit, Lesson = lesson, Translation = translation, Activity = activity }
        ).TagWith("LearningLessons/Plan").ToListAsync(ct);
        if (rows.Count == 0) return null;
        var head = rows[0]; var effectiveLocale = locale ?? head.Profile.ExplanationLanguage;
        var activities = rows.Where(row => row.Activity != null).Select(row => row.Activity).ToArray();
        var ids = activities.Select(row => row.Id).ToArray();
        var sources = ids.Length == 0 ? new Dictionary<long, CurriculumActivitySourceRow>() :
            (await CurriculumActivitySources.GetAsync(db, ids, effectiveLocale, ct)).ToDictionary(row => row.ActivityId);
        var snapshots = new List<LearningLessonActivitySnapshot>();
        var presentation = new List<LearningLessonActivityDto>();
        foreach (var activity in activities)
        {
            sources.TryGetValue(activity.Id, out var source);
            var metadata = source is null ? null : new LearningActivitySourceDto(source.Code, source.RelatedCode,
                source.NativeTitle, source.Title, source.Locale, source.Locale != effectiveLocale, source.Version, source.RelatedVersion,
                source.TemplateId?.ToString(), source.TemplateRevision, source.TemplateVersion);
            presentation.Add(LearningLessonActivityDto.From(activity, metadata, source?.QuestionCount));
            if (source is not null && (activity.Kind != Domain.Curriculum.LearningActivityKind.HandwritingPractice || source.TemplateId.HasValue))
                snapshots.Add(LearningLessonActivitySnapshot.FromCatalog(activity.Id, activity, source.Version, source.RelatedVersion,
                    source.TemplateId, source.TemplateVersion, source.UpdatedAt));
        }
        if (transaction is not null) await transaction.CommitAsync(ct);
        return new(head.Profile, head.Language, head.Course, head.Unit, head.Lesson, head.Translation, snapshots, presentation);
    }

    public async Task<LearningLessonSession> CreateAsync(long userId, LearningLessonSession session, LearningLessonProgress progress, CancellationToken ct)
    {
        if (session.Version != 1 || session.Status != LearningLessonSessionStatus.InProgress || session.Items.Count != session.ActivityCount ||
            session.Items.Any(row => row.CompletedAt.HasValue) || progress.Version != 1 || progress.LearningProfileId != session.LearningProfileId ||
            progress.LearningLessonId != session.LearningLessonId || progress.LanguageId != session.LanguageId || progress.CompletedSessionCount != 0)
            throw new InvalidOperationException("Only a new lesson aggregate and matching empty progress can be inserted.");
        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, ct);
            var plan = await GetPlanAsync(userId, session.LearningProfileId, session.LearningLessonId, null, ct);
            if (plan is null || plan.ContentRevision != session.ContentRevision || plan.Profile.ExplanationLanguage != session.ExplanationLanguage ||
                plan.Translation?.Version != session.TranslationVersion || plan.Translation?.Locale != session.TranslationLocale)
                throw ChangedContent();
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO learning_lesson_progress
                    (id,learning_profile_id,learning_lesson_id,language_id,target_language,completed_session_count,version,created_at,updated_at)
                VALUES ({progress.Id},{progress.LearningProfileId},{progress.LearningLessonId},{progress.LanguageId},{progress.TargetLanguage},0,1,{progress.CreatedAt},{progress.UpdatedAt})
                ON CONFLICT (learning_profile_id,target_language,learning_lesson_id) DO NOTHING
                """, ct);
            db.LearningLessonSessions.Add(session);
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return session;
        }
        catch (Exception error) when (Race(error))
        {
            db.ChangeTracker.Clear();
            var existing = await FindRequestAsync(userId, session.LearningProfileId, session.RequestId, ct);
            if (existing is not null && existing.LearningLessonId == session.LearningLessonId && existing.LessonVersion == session.LessonVersion) return existing;
            throw new ConflictException("The lesson changed or an active session already exists. Reload progress/next and resume its active session before starting another.");
        }
    }

    public async Task<LearningLessonSessionPage> GetPageAsync(long userId, long profileId, long? lessonId,
        LearningLessonSessionStatus? status, int pageSize, long? before, CancellationToken ct)
    {
        var query = Owned(userId, profileId);
        if (lessonId.HasValue) query = query.Where(row => row.LearningLessonId == lessonId);
        if (status.HasValue) query = query.Where(row => row.Status == status);
        if (before.HasValue) query = query.Where(row => row.Id < before);
        var rows = await query.OrderByDescending(row => row.Id).Take(pageSize + 1).Select(row => new LearningLessonSessionSummaryDto(
            row.Id.ToString(), row.RequestId, row.LearningProfileId.ToString(), row.LearningLessonId.ToString(), row.LessonCode, row.Title,
            row.LanguageId.ToString(), row.TargetLanguage, row.ExplanationLanguage, row.LessonVersion, row.ContentRevision, row.ActivityCount,
            row.Items.Count(item => item.CompletedAt != null), row.Status, row.Version, row.CreatedAt, row.UpdatedAt, row.EndedAt, row.ProgressRecordedAt)).ToListAsync(ct);
        if (rows.Count == 0 && !await db.LearningProfiles.AnyAsync(row => row.Id == profileId && row.UserId == userId, ct))
            throw new NotFoundException("Learning profile was not found.");
        var more = rows.Count > pageSize; if (more) rows.RemoveAt(rows.Count - 1);
        return new(rows, more ? rows[^1].Id : null);
    }

    private static ConflictException Changed() => new("The lesson session changed. Reload before retrying.");
    private static ConflictException ChangedContent() => new("The lesson plan or source edition changed. Abandon this session and start the current edition.");
    private static bool Race(Exception error)
    {
        // Npgsql may wrap serialization/deadlock failures in an execution-strategy exception.
        // Inspect typed inner exceptions so normal optimistic races consistently become HTTP 409.
        for (Exception? current = error; current is not null; current = current.InnerException)
            if (current is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation or PostgresErrorCodes.ForeignKeyViolation
                or PostgresErrorCodes.SerializationFailure or PostgresErrorCodes.DeadlockDetected }) return true;
        return false;
    }
}
