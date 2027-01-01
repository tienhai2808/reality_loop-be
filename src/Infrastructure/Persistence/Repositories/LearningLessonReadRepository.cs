using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.LearningLessons.Models;
using Infrastructure.Persistence.Queries;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

internal sealed class LearningLessonReadRepository(ApplicationDbContext db) : ILearningLessonReadRepository
{
    private IQueryable<Domain.LearningProfiles.LearningProfile> Scope(long userId, long profileId, long? courseId, long? unitId = null) =>
        db.LearningProfiles.AsNoTracking().Where(profile => profile.Id == profileId && profile.UserId == userId &&
            (courseId == null || db.LearningCourses.Any(course => course.Id == courseId && course.IsPublished &&
                db.Languages.Any(language => language.Id == course.LanguageId && language.Code == profile.TargetLanguage && language.IsEnabled))) &&
            (unitId == null || db.LearningUnits.Any(unit => unit.Id == unitId && unit.IsPublished &&
                db.LearningCourses.Any(course => course.Id == unit.LearningCourseId && course.IsPublished && (courseId == null || course.Id == courseId) &&
                    db.Languages.Any(language => language.Id == course.LanguageId && language.Code == profile.TargetLanguage && language.IsEnabled)))));

    public async Task<LearningLessonProgressPage> GetProgressAsync(long userId, long profileId, long? courseId, long? unitId, int pageSize, long? after, CancellationToken ct)
    {
        var query = LearningLessonQueries.Rows(db, userId, profileId, courseId, unitId);
        if (after.HasValue) query = query.Where(row => row.LessonId > after);
        var items = await query.OrderBy(row => row.LessonId).Take(pageSize + 1).Select(LearningLessonQueries.Dto).TagWith("LearningLessons/Progress").ToListAsync(ct);
        if (items.Count == 0 && !await Scope(userId, profileId, courseId, unitId).AnyAsync(ct)) throw new NotFoundException("Learning profile or published curriculum scope was not found.");
        var more = items.Count > pageSize; if (more) items.RemoveAt(items.Count - 1);
        return new(items, more ? items[^1].LearningLessonId : null);
    }

    public Task<LearningLessonProgressDto?> GetProgressDetailAsync(long userId, long profileId, long lessonId, CancellationToken ct) =>
        LearningLessonQueries.Rows(db, userId, profileId).Where(row => row.LessonId == lessonId).Select(LearningLessonQueries.Dto)
            .TagWith("LearningLessons/Progress").SingleOrDefaultAsync(ct);

    public async Task<LearningLessonProgressSummaryDto?> GetSummaryAsync(long userId, long profileId, long? courseId, long? unitId, CancellationToken ct)
    {
        var totals = from row in LearningLessonQueries.Rows(db, userId, profileId, courseId, unitId)
            group row by row.ProfileId into lessons
            select new { ProfileId = lessons.Key, Total = lessons.Count(), Completed = lessons.Count(row => row.CurrentCompleted),
                Previous = lessons.Count(row => row.Count > 0), Active = lessons.Count(row => row.ActiveId != null) };
        return await (from profile in Scope(userId, profileId, courseId, unitId)
            from stats in totals.Where(row => row.ProfileId == profile.Id).DefaultIfEmpty()
            select new LearningLessonProgressSummaryDto(profile.Id.ToString(), profile.TargetLanguage, (int?)stats.Total ?? 0,
                (int?)stats.Completed ?? 0, (int?)stats.Previous ?? 0, (int?)stats.Active ?? 0))
            .TagWith("LearningLessons/Summary").SingleOrDefaultAsync(ct);
    }

    public async Task<LearningLessonNextDto?> GetNextAsync(long userId, long profileId, long? courseId, CancellationToken ct)
    {
        var rows = LearningLessonQueries.Rows(db, userId, profileId, courseId);
        var candidate = rows.Where(row => row.ActiveId != null || !row.CurrentCompleted)
            .OrderByDescending(row => row.ActiveId != null).ThenByDescending(row => row.ActiveUpdatedAt)
            .ThenBy(row => row.CourseOrder).ThenBy(row => row.CourseId).ThenBy(row => row.UnitOrder).ThenBy(row => row.UnitId)
            .ThenBy(row => row.LessonOrder).ThenBy(row => row.LessonId).Take(1);
        var selected = await (from profile in Scope(userId, profileId, courseId)
            from lesson in candidate.DefaultIfEmpty()
            select new
            {
                ProfileId = profile.Id, profile.TargetLanguage,
                Enabled = db.Languages.Any(language => language.Code == profile.TargetLanguage && language.IsEnabled), HasContent = rows.Any(),
                LessonId = (long?)lesson.LessonId, CourseId = (long?)lesson.CourseId, lesson.CourseCode, UnitId = (long?)lesson.UnitId,
                lesson.UnitCode, lesson.LessonCode, lesson.Title, lesson.Locale, LessonVersion = (long?)lesson.LessonVersion,
                Count = (long?)lesson.Count, Current = (bool?)lesson.CurrentCompleted, lesson.ActiveId,
                lesson.FirstAt, lesson.LastAt, lesson.LastVersion, lesson.LastRevision, lesson.Version, lesson.UpdatedAt
            }).TagWith("LearningLessons/Next").SingleOrDefaultAsync(ct);
        if (selected is null) return null;
        var next = selected.LessonId.HasValue ? new LearningLessonProgressDto(selected.ProfileId.ToString(), selected.LessonId.Value.ToString(),
            selected.CourseId!.Value.ToString(), selected.CourseCode, selected.UnitId!.Value.ToString(), selected.UnitCode, selected.LessonCode,
            selected.Title, selected.Locale, selected.LessonVersion!.Value, selected.Count!.Value, selected.Current!.Value,
            selected.ActiveId?.ToString(), selected.FirstAt, selected.LastAt, selected.LastVersion, selected.LastRevision, selected.Version, selected.UpdatedAt) : null;
        return new(selected.ProfileId.ToString(), selected.TargetLanguage, selected.Enabled, selected.HasContent,
            selected.HasContent && next is null, next);
    }
}
