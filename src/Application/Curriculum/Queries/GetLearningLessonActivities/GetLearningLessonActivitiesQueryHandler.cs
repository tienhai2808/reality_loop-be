using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.Curriculum.Models;

namespace Application.Curriculum.Queries.GetLearningLessonActivities;

public sealed class GetLearningLessonActivitiesQueryHandler(ICurriculumReadRepository repository)
{
    public async Task<CurriculumPage<LearningLessonActivityDto>> Handle(GetLearningLessonActivitiesQuery query, CancellationToken ct)
    {
        var language = CatalogQueryValidation.Language(query.LanguageCode);
        var courseCode = CatalogQueryValidation.Code(query.CourseCode);
        var unitCode = CatalogQueryValidation.Code(query.UnitCode);
        var lessonCode = CatalogQueryValidation.Code(query.LessonCode);
        var locale = CatalogQueryValidation.Locale(query.Locale);
        var cursor = CatalogQueryValidation.Page(query.PageSize, query.After);
        return await repository.GetActivitiesAsync(language, courseCode, unitCode, lessonCode, locale, query.PageSize, cursor, ct);
    }
}
