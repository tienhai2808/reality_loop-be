using Application.LearningLessons.Models;
using Domain.LearningLessons;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Queries;

internal sealed class LearningLessonRow
{
    public long ProfileId { get; init; }
    public string TargetLanguage { get; init; } = null!;
    public long LessonId { get; init; }
    public long CourseId { get; init; }
    public string CourseCode { get; init; } = null!;
    public int CourseOrder { get; init; }
    public long UnitId { get; init; }
    public string UnitCode { get; init; } = null!;
    public int UnitOrder { get; init; }
    public string LessonCode { get; init; } = null!;
    public int LessonOrder { get; init; }
    public string Title { get; init; } = null!;
    public string? Locale { get; init; }
    public long LessonVersion { get; init; }
    public long Count { get; init; }
    public bool CurrentCompleted { get; init; }
    public long? ActiveId { get; init; }
    public DateTimeOffset? ActiveUpdatedAt { get; init; }
    public DateTimeOffset? FirstAt { get; init; }
    public DateTimeOffset? LastAt { get; init; }
    public long? LastVersion { get; init; }
    public string? LastRevision { get; init; }
    public long? Version { get; init; }
    public DateTimeOffset? UpdatedAt { get; init; }
}

internal static class LearningLessonQueries
{
    // Edition matching is relational, so summary/next remain one SQL instead of fetching every
    // lesson's plan or treating an obsolete completion as completion of today's catalog.
    private static IQueryable<LearningLessonSession> CurrentCompleted(ApplicationDbContext db, long profileId)
    {
        var activities = db.LearningLessonActivities.AsNoTracking().Where(row => row.IsPublished);
        var sources = CurriculumActivitySources.Query(db, activities, "en", withCounts: false);
        var matches = from item in db.LearningLessonSessionItems.AsNoTracking()
            join activity in activities on item.LearningLessonActivityId equals activity.Id
            join source in sources on activity.Id equals source.ActivityId
            where item.LearningProfileId == profileId && item.CompletedAt != null && item.ActivityVersion == activity.Version &&
                item.SourceVersion == source.Version && item.RelatedSourceVersion == source.RelatedVersion &&
                item.TemplateId == source.TemplateId && item.TemplateVersion == source.TemplateVersion &&
                item.WritingSystemId == activity.WritingSystemId && item.WritingSystemItemId == activity.WritingSystemItemId &&
                item.PronunciationRuleId == activity.PronunciationRuleId && item.VocabularyEntryId == activity.VocabularyEntryId &&
                item.VocabularySenseId == activity.VocabularySenseId && item.GrammarPointId == activity.GrammarPointId &&
                item.LearningTopicId == activity.LearningTopicId && item.ReadingPassageId == activity.ReadingPassageId &&
                item.Position == activities.Count(other => other.LearningLessonId == activity.LearningLessonId &&
                    (other.SortOrder < activity.SortOrder || (other.SortOrder == activity.SortOrder && other.Id < activity.Id)))
            select item.SessionId;
        return from session in db.LearningLessonSessions.AsNoTracking()
            join lesson in db.LearningLessons.AsNoTracking() on session.LearningLessonId equals lesson.Id
            join unit in db.LearningUnits.AsNoTracking() on lesson.LearningUnitId equals unit.Id
            join course in db.LearningCourses.AsNoTracking() on unit.LearningCourseId equals course.Id
            where session.LearningProfileId == profileId && session.Status == LearningLessonSessionStatus.Completed && session.ProgressRecordedAt != null &&
                lesson.IsPublished && unit.IsPublished && course.IsPublished && session.LessonVersion == lesson.Version &&
                session.UnitVersion == unit.Version && session.CourseVersion == course.Version &&
                session.ActivityCount == activities.Count(activity => activity.LearningLessonId == lesson.Id) &&
                session.ActivityCount == matches.Count(sessionId => sessionId == session.Id)
            select session;
    }

    internal static IQueryable<LearningLessonRow> Rows(ApplicationDbContext db, long userId, long profileId, long? courseId = null, long? unitId = null)
    {
        var completed = CurrentCompleted(db, profileId);
        return from profile in db.LearningProfiles.AsNoTracking()
            join language in db.Languages.AsNoTracking() on profile.TargetLanguage equals language.Code
            join course in db.LearningCourses.AsNoTracking() on language.Id equals course.LanguageId
            join unit in db.LearningUnits.AsNoTracking() on course.Id equals unit.LearningCourseId
            join lesson in db.LearningLessons.AsNoTracking() on unit.Id equals lesson.LearningUnitId
            from text in db.LearningLessonTranslations.AsNoTracking().Where(text => text.LearningLessonId == lesson.Id && text.LessonVersion == lesson.Version &&
                (text.Locale == profile.ExplanationLanguage || text.Locale == "en")).OrderBy(text => text.Locale == profile.ExplanationLanguage ? 0 : 1).Take(1).DefaultIfEmpty()
            from progress in db.LearningLessonProgress.AsNoTracking().Where(row => row.LearningProfileId == profile.Id && row.LearningLessonId == lesson.Id).DefaultIfEmpty()
            from active in db.LearningLessonSessions.AsNoTracking().Where(row => row.LearningProfileId == profile.Id && row.LearningLessonId == lesson.Id &&
                row.Status == LearningLessonSessionStatus.InProgress).DefaultIfEmpty()
            where profile.Id == profileId && profile.UserId == userId && language.IsEnabled && course.IsPublished && unit.IsPublished && lesson.IsPublished &&
                (courseId == null || course.Id == courseId) && (unitId == null || unit.Id == unitId)
            select new LearningLessonRow
            {
                ProfileId = profile.Id, TargetLanguage = profile.TargetLanguage, LessonId = lesson.Id, CourseId = course.Id,
                CourseCode = course.Code, CourseOrder = course.SortOrder, UnitId = unit.Id, UnitCode = unit.Code, UnitOrder = unit.SortOrder,
                LessonCode = lesson.Code, LessonOrder = lesson.SortOrder, Title = text == null ? lesson.NativeTitle : text.Title,
                Locale = text == null ? null : text.Locale, LessonVersion = lesson.Version, Count = (long?)progress.CompletedSessionCount ?? 0,
                CurrentCompleted = completed.Any(row => row.LearningLessonId == lesson.Id), ActiveId = (long?)active.Id,
                ActiveUpdatedAt = (DateTimeOffset?)active.UpdatedAt, FirstAt = progress.FirstCompletedAt, LastAt = progress.LastCompletedAt,
                LastVersion = progress.LastCompletedLessonVersion, LastRevision = progress.LastCompletedContentRevision,
                Version = (long?)progress.Version, UpdatedAt = (DateTimeOffset?)progress.UpdatedAt
            };
    }

    internal static System.Linq.Expressions.Expression<Func<LearningLessonRow, LearningLessonProgressDto>> Dto => row =>
        new LearningLessonProgressDto(row.ProfileId.ToString(), row.LessonId.ToString(), row.CourseId.ToString(), row.CourseCode,
            row.UnitId.ToString(), row.UnitCode, row.LessonCode, row.Title, row.Locale, row.LessonVersion, row.Count, row.CurrentCompleted,
            row.ActiveId == null ? null : row.ActiveId.Value.ToString(), row.FirstAt, row.LastAt, row.LastVersion, row.LastRevision, row.Version, row.UpdatedAt);
}
