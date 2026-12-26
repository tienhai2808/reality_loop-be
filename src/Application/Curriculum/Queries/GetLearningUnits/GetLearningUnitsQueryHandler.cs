using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.Curriculum.Models;

namespace Application.Curriculum.Queries.GetLearningUnits;

public sealed class GetLearningUnitsQueryHandler(ICurriculumReadRepository repository)
{
    public async Task<CurriculumPage<LearningUnitSummaryDto>> Handle(GetLearningUnitsQuery query, CancellationToken ct)
    {
        var language = CatalogQueryValidation.Language(query.LanguageCode);
        var courseCode = CatalogQueryValidation.Code(query.CourseCode);
        var locale = CatalogQueryValidation.Locale(query.Locale);
        var cursor = CatalogQueryValidation.Page(query.PageSize, query.After);
        return await repository.GetUnitsAsync(language, courseCode, locale, query.PageSize, cursor, ct);
    }
}
