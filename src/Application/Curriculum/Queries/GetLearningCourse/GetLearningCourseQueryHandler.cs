using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.Curriculum.Models;

namespace Application.Curriculum.Queries.GetLearningCourse;

public sealed class GetLearningCourseQueryHandler(ICurriculumReadRepository repository)
{
    public async Task<LearningCourseDto> Handle(GetLearningCourseQuery query, CancellationToken ct)
    {
        var language = CatalogQueryValidation.Language(query.LanguageCode);
        var courseCode = CatalogQueryValidation.Code(query.CourseCode);
        var locale = CatalogQueryValidation.Locale(query.Locale);
        return await repository.GetCourseAsync(language, courseCode, locale, ct)
            ?? throw new NotFoundException("The published curriculum node was not found.");
    }
}
