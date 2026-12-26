using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.Curriculum.Models;

namespace Application.Curriculum.Queries.GetLearningUnit;

public sealed class GetLearningUnitQueryHandler(ICurriculumReadRepository repository)
{
    public async Task<LearningUnitDto> Handle(GetLearningUnitQuery query, CancellationToken ct)
    {
        var language = CatalogQueryValidation.Language(query.LanguageCode);
        var courseCode = CatalogQueryValidation.Code(query.CourseCode);
        var unitCode = CatalogQueryValidation.Code(query.UnitCode);
        var locale = CatalogQueryValidation.Locale(query.Locale);
        return await repository.GetUnitAsync(language, courseCode, unitCode, locale, ct)
            ?? throw new NotFoundException("The published curriculum node was not found.");
    }
}
