using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.Curriculum.Models;

namespace Application.Curriculum.Queries.GetLearningLessons;

public sealed class GetLearningLessonsQueryHandler(ICurriculumReadRepository repository)
{
    public async Task<CurriculumPage<LearningLessonSummaryDto>> Handle(GetLearningLessonsQuery query, CancellationToken ct)
    {
        var language = CatalogQueryValidation.Language(query.LanguageCode);
        var courseCode = CatalogQueryValidation.Code(query.CourseCode);
        var unitCode = CatalogQueryValidation.Code(query.UnitCode);
        var locale = CatalogQueryValidation.Locale(query.Locale);
        var cursor = CatalogQueryValidation.Page(query.PageSize, query.After);
        return await repository.GetLessonsAsync(language, courseCode, unitCode, locale, query.PageSize, cursor, ct);
    }
}
