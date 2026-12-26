using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.Curriculum.Models;

namespace Application.Curriculum.Queries.GetLearningCourses;

public sealed class GetLearningCoursesQueryHandler(ICurriculumReadRepository repository)
{
    public async Task<CurriculumPage<LearningCourseSummaryDto>> Handle(GetLearningCoursesQuery query, CancellationToken ct)
    {
        var language = CatalogQueryValidation.Language(query.LanguageCode);
        var locale = CatalogQueryValidation.Locale(query.Locale);
        var cursor = CatalogQueryValidation.Page(query.PageSize, query.After);
        return await repository.GetCoursesAsync(language, locale, query.PageSize, cursor, ct);
    }
}
