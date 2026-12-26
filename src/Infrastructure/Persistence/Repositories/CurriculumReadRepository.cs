using System.Data;
using System.Linq.Expressions;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Models;
using Application.Curriculum.Models;
using Domain.Curriculum;
using Infrastructure.Persistence.Queries;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

internal sealed class CurriculumReadRepository(ApplicationDbContext db) : ICurriculumReadRepository
{
    private IQueryable<LearningCourse> Courses(string language) =>
        from course in db.LearningCourses.AsNoTracking()
        join source in db.Languages.AsNoTracking() on course.LanguageId equals source.Id
        where source.Code == language && source.IsEnabled && course.IsPublished
        select course;

    private IQueryable<LearningUnit> Units(string language, string courseCode) =>
        from unit in db.LearningUnits.AsNoTracking()
        join course in Courses(language).Where(course => course.Code == courseCode)
            on new { Id = unit.LearningCourseId, unit.LanguageId } equals new { course.Id, course.LanguageId }
        where unit.IsPublished
        select unit;

    private IQueryable<LearningLesson> Lessons(string language, string courseCode, string unitCode) =>
        from lesson in db.LearningLessons.AsNoTracking()
        join unit in Units(language, courseCode).Where(unit => unit.Code == unitCode)
            on new { Id = lesson.LearningUnitId, lesson.LanguageId } equals new { unit.Id, unit.LanguageId }
        where lesson.IsPublished
        select lesson;

    private IQueryable<LearningLessonActivity> Activities(string language, string courseCode, string unitCode, string lessonCode) =>
        from activity in db.LearningLessonActivities.AsNoTracking()
        join lesson in Lessons(language, courseCode, unitCode).Where(lesson => lesson.Code == lessonCode)
            on new { Id = activity.LearningLessonId, activity.LanguageId } equals new { lesson.Id, lesson.LanguageId }
        where activity.IsPublished
        select activity;

    private sealed class NodeRow
    {
        public long Id { get; init; }
        public long ParentId { get; init; }
        public string Code { get; init; } = null!;
        public string NativeTitle { get; init; } = null!;
        public string Title { get; init; } = null!;
        public string NativeText { get; init; } = null!;
        public string Text { get; init; } = null!;
        public string? TranslationLocale { get; init; }
        public long? TranslationVersion { get; init; }
        public int SortOrder { get; init; }
        public long Version { get; init; }
        public DateTimeOffset UpdatedAt { get; init; }
        public int ChildCount { get; init; }
    }

    private IQueryable<NodeRow> CourseRows(IQueryable<LearningCourse> query, string locale) =>
        from node in query
        from text in db.LearningCourseTranslations.AsNoTracking()
            .Where(text => text.LearningCourseId == node.Id && text.CourseVersion == node.Version && (text.Locale == locale || text.Locale == "en"))
            .OrderBy(text => text.Locale == locale ? 0 : 1).Take(1).DefaultIfEmpty()
        select new NodeRow
        {
            Id = node.Id, ParentId = 0, Code = node.Code, NativeTitle = node.NativeTitle,
            Title = text == null ? node.NativeTitle : text.Title,
            NativeText = node.NativeDescription, Text = text == null ? node.NativeDescription : text.Description,
            TranslationLocale = text == null ? null : text.Locale, TranslationVersion = text == null ? null : (long?)text.Version,
            SortOrder = node.SortOrder, Version = node.Version, UpdatedAt = node.UpdatedAt,
            ChildCount = db.LearningUnits.Count(child => child.LearningCourseId == node.Id && child.LanguageId == node.LanguageId && child.IsPublished)
        };

    private IQueryable<NodeRow> UnitRows(IQueryable<LearningUnit> query, string locale) =>
        from node in query
        from text in db.LearningUnitTranslations.AsNoTracking()
            .Where(text => text.LearningUnitId == node.Id && text.UnitVersion == node.Version && (text.Locale == locale || text.Locale == "en"))
            .OrderBy(text => text.Locale == locale ? 0 : 1).Take(1).DefaultIfEmpty()
        select new NodeRow
        {
            Id = node.Id, ParentId = node.LearningCourseId, Code = node.Code, NativeTitle = node.NativeTitle,
            Title = text == null ? node.NativeTitle : text.Title,
            NativeText = node.NativeDescription, Text = text == null ? node.NativeDescription : text.Description,
            TranslationLocale = text == null ? null : text.Locale, TranslationVersion = text == null ? null : (long?)text.Version,
            SortOrder = node.SortOrder, Version = node.Version, UpdatedAt = node.UpdatedAt,
            ChildCount = db.LearningLessons.Count(child => child.LearningUnitId == node.Id && child.LanguageId == node.LanguageId && child.IsPublished)
        };

    private IQueryable<NodeRow> LessonRows(IQueryable<LearningLesson> query, string locale) =>
        from node in query
        from text in db.LearningLessonTranslations.AsNoTracking()
            .Where(text => text.LearningLessonId == node.Id && text.LessonVersion == node.Version && (text.Locale == locale || text.Locale == "en"))
            .OrderBy(text => text.Locale == locale ? 0 : 1).Take(1).DefaultIfEmpty()
        select new NodeRow
        {
            Id = node.Id, ParentId = node.LearningUnitId, Code = node.Code, NativeTitle = node.NativeTitle,
            Title = text == null ? node.NativeTitle : text.Title,
            NativeText = node.NativeObjective, Text = text == null ? node.NativeObjective : text.Objective,
            TranslationLocale = text == null ? null : text.Locale, TranslationVersion = text == null ? null : (long?)text.Version,
            SortOrder = node.SortOrder, Version = node.Version, UpdatedAt = node.UpdatedAt,
            ChildCount = db.LearningLessonActivities.Count(child => child.LearningLessonId == node.Id && child.LanguageId == node.LanguageId && child.IsPublished)
        };

    private static Expression<Func<NodeRow, LearningCourseSummaryDto>> CourseSummary(string locale, string language) => row =>
        new LearningCourseSummaryDto(row.Id.ToString(), language, row.Code, row.NativeTitle, row.Title, row.TranslationLocale,
            row.TranslationLocale != locale, row.TranslationVersion, row.SortOrder, row.Version, row.UpdatedAt, row.ChildCount);

    public async Task<CurriculumPage<LearningCourseSummaryDto>> GetCoursesAsync(string language, string locale,
        int pageSize, CatalogCursor? cursor, CancellationToken ct)
    {
        var query = Courses(language);
        if (cursor is not null) query = query.Where(node => node.SortOrder > cursor.SortOrder ||
            (node.SortOrder == cursor.SortOrder && node.Id > cursor.Id));
        var page = query.OrderBy(node => node.SortOrder).ThenBy(node => node.Id).Take(pageSize + 1);
        var items = await CourseRows(page, locale).OrderBy(row => row.SortOrder).ThenBy(row => row.Id)
            .Select(CourseSummary(locale, language)).ToListAsync(ct);
        if (items.Count == 0 && !await db.Languages.AnyAsync(row => row.Code == language && row.IsEnabled, ct))
            throw new NotFoundException("The published curriculum parent was not found.");
        var hasNext = items.Count > pageSize;
        if (hasNext) items.RemoveAt(items.Count - 1);
        return new(items, hasNext ? CatalogCursor.Encode(items[^1].SortOrder, items[^1].Id) : null);
    }

    public Task<LearningCourseDto?> GetCourseAsync(string language, string courseCode, string locale, CancellationToken ct) =>
        CourseRows(Courses(language).Where(node => node.Code == courseCode), locale)
            .Select(row => new LearningCourseDto(new LearningCourseSummaryDto(row.Id.ToString(), language, row.Code, row.NativeTitle, row.Title, row.TranslationLocale,
            row.TranslationLocale != locale, row.TranslationVersion, row.SortOrder, row.Version, row.UpdatedAt, row.ChildCount), row.NativeText, row.Text)).SingleOrDefaultAsync(ct);

    private static Expression<Func<NodeRow, LearningUnitSummaryDto>> UnitSummary(string locale) => row =>
        new LearningUnitSummaryDto(row.Id.ToString(), row.ParentId.ToString(), row.Code, row.NativeTitle, row.Title, row.TranslationLocale,
            row.TranslationLocale != locale, row.TranslationVersion, row.SortOrder, row.Version, row.UpdatedAt, row.ChildCount);

    public async Task<CurriculumPage<LearningUnitSummaryDto>> GetUnitsAsync(string language, string courseCode, string locale,
        int pageSize, CatalogCursor? cursor, CancellationToken ct)
    {
        var query = Units(language, courseCode);
        if (cursor is not null) query = query.Where(node => node.SortOrder > cursor.SortOrder ||
            (node.SortOrder == cursor.SortOrder && node.Id > cursor.Id));
        var page = query.OrderBy(node => node.SortOrder).ThenBy(node => node.Id).Take(pageSize + 1);
        var items = await UnitRows(page, locale).OrderBy(row => row.SortOrder).ThenBy(row => row.Id)
            .Select(UnitSummary(locale)).ToListAsync(ct);
        if (items.Count == 0 && !await Courses(language).AnyAsync(row => row.Code == courseCode, ct))
            throw new NotFoundException("The published curriculum parent was not found.");
        var hasNext = items.Count > pageSize;
        if (hasNext) items.RemoveAt(items.Count - 1);
        return new(items, hasNext ? CatalogCursor.Encode(items[^1].SortOrder, items[^1].Id) : null);
    }

    public Task<LearningUnitDto?> GetUnitAsync(string language, string courseCode, string unitCode, string locale, CancellationToken ct) =>
        UnitRows(Units(language, courseCode).Where(node => node.Code == unitCode), locale)
            .Select(row => new LearningUnitDto(new LearningUnitSummaryDto(row.Id.ToString(), row.ParentId.ToString(), row.Code, row.NativeTitle, row.Title, row.TranslationLocale,
            row.TranslationLocale != locale, row.TranslationVersion, row.SortOrder, row.Version, row.UpdatedAt, row.ChildCount), row.NativeText, row.Text)).SingleOrDefaultAsync(ct);

    private static Expression<Func<NodeRow, LearningLessonSummaryDto>> LessonSummary(string locale) => row =>
        new LearningLessonSummaryDto(row.Id.ToString(), row.ParentId.ToString(), row.Code, row.NativeTitle, row.Title, row.TranslationLocale,
            row.TranslationLocale != locale, row.TranslationVersion, row.SortOrder, row.Version, row.UpdatedAt, row.ChildCount);

    public async Task<CurriculumPage<LearningLessonSummaryDto>> GetLessonsAsync(string language, string courseCode, string unitCode, string locale,
        int pageSize, CatalogCursor? cursor, CancellationToken ct)
    {
        var query = Lessons(language, courseCode, unitCode);
        if (cursor is not null) query = query.Where(node => node.SortOrder > cursor.SortOrder ||
            (node.SortOrder == cursor.SortOrder && node.Id > cursor.Id));
        var page = query.OrderBy(node => node.SortOrder).ThenBy(node => node.Id).Take(pageSize + 1);
        var items = await LessonRows(page, locale).OrderBy(row => row.SortOrder).ThenBy(row => row.Id)
            .Select(LessonSummary(locale)).ToListAsync(ct);
        if (items.Count == 0 && !await Units(language, courseCode).AnyAsync(row => row.Code == unitCode, ct))
            throw new NotFoundException("The published curriculum parent was not found.");
        var hasNext = items.Count > pageSize;
        if (hasNext) items.RemoveAt(items.Count - 1);
        return new(items, hasNext ? CatalogCursor.Encode(items[^1].SortOrder, items[^1].Id) : null);
    }

    public Task<LearningLessonDto?> GetLessonAsync(string language, string courseCode, string unitCode, string lessonCode, string locale, CancellationToken ct) =>
        LessonRows(Lessons(language, courseCode, unitCode).Where(node => node.Code == lessonCode), locale)
            .Select(row => new LearningLessonDto(new LearningLessonSummaryDto(row.Id.ToString(), row.ParentId.ToString(), row.Code, row.NativeTitle, row.Title, row.TranslationLocale,
            row.TranslationLocale != locale, row.TranslationVersion, row.SortOrder, row.Version, row.UpdatedAt, row.ChildCount), row.NativeText, row.Text)).SingleOrDefaultAsync(ct);

    public async Task<CurriculumPage<LearningLessonActivityDto>> GetActivitiesAsync(string language, string courseCode, string unitCode,
        string lessonCode, string locale, int pageSize, CatalogCursor? cursor, CancellationToken ct)
    {
        // The bounded activity page and heterogeneous source batch use one short read snapshot.
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, ct);
        var query = Activities(language, courseCode, unitCode, lessonCode);
        if (cursor is not null) query = query.Where(node => node.SortOrder > cursor.SortOrder ||
            (node.SortOrder == cursor.SortOrder && node.Id > cursor.Id));
        var rows = await query.OrderBy(node => node.SortOrder).ThenBy(node => node.Id).Take(pageSize + 1).TagWith("Curriculum/Activities").ToListAsync(ct);
        if (rows.Count == 0 && !await Lessons(language, courseCode, unitCode).AnyAsync(node => node.Code == lessonCode, ct))
            throw new NotFoundException("The published curriculum lesson was not found.");
        var hasNext = rows.Count > pageSize;
        if (hasNext) rows.RemoveAt(rows.Count - 1);
        var items = await ResolveActivities(rows, locale, ct);
        await transaction.CommitAsync(ct);
        return new(items, hasNext ? CatalogCursor.Encode(rows[^1].SortOrder, rows[^1].Id.ToString()) : null);
    }

    public async Task<LearningLessonActivityDto?> GetActivityAsync(string language, string courseCode, string unitCode, string lessonCode,
        string activityCode, string locale, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, ct);
        var row = await Activities(language, courseCode, unitCode, lessonCode).TagWith("Curriculum/Activities").SingleOrDefaultAsync(node => node.Code == activityCode, ct);
        var items = await ResolveActivities(row is null ? [] : [row], locale, ct);
        await transaction.CommitAsync(ct);
        return items.SingleOrDefault();
    }

    private async Task<IReadOnlyList<LearningLessonActivityDto>> ResolveActivities(IReadOnlyCollection<LearningLessonActivity> rows, string locale, CancellationToken ct)
    {
        if (rows.Count == 0) return [];
        var ids = rows.Select(row => row.Id).ToArray();
        var sources = (await CurriculumActivitySources.GetAsync(db, ids, locale, ct)).ToDictionary(row => row.ActivityId);
        return rows.Select(row =>
        {
            sources.TryGetValue(row.Id, out var source);
            var metadata = source is null ? null : new LearningActivitySourceDto(source.Code, source.RelatedCode,
                source.NativeTitle, source.Title, source.Locale, source.Locale != locale, source.Version, source.RelatedVersion,
                source.TemplateId?.ToString(), source.TemplateRevision, source.TemplateVersion);
            return LearningLessonActivityDto.From(row, metadata, source?.QuestionCount);
        }).ToArray();
    }
}
