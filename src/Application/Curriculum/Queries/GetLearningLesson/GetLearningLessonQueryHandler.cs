using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.Curriculum.Models;

namespace Application.Curriculum.Queries.GetLearningLesson;

public sealed class GetLearningLessonQueryHandler(ICurriculumReadRepository repository)
{
    public async Task<LearningLessonDto> Handle(GetLearningLessonQuery query, CancellationToken ct)
    {
        var language = CatalogQueryValidation.Language(query.LanguageCode);
        var courseCode = CatalogQueryValidation.Code(query.CourseCode);
        var unitCode = CatalogQueryValidation.Code(query.UnitCode);
        var lessonCode = CatalogQueryValidation.Code(query.LessonCode);
        var locale = CatalogQueryValidation.Locale(query.Locale);
        return await repository.GetLessonAsync(language, courseCode, unitCode, lessonCode, locale, ct)
            ?? throw new NotFoundException("The published curriculum node was not found.");
    }
}
