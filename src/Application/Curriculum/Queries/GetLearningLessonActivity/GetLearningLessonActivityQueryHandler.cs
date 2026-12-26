using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.Curriculum.Models;

namespace Application.Curriculum.Queries.GetLearningLessonActivity;

public sealed class GetLearningLessonActivityQueryHandler(ICurriculumReadRepository repository)
{
    public async Task<LearningLessonActivityDto> Handle(GetLearningLessonActivityQuery query, CancellationToken ct)
    {
        var language = CatalogQueryValidation.Language(query.LanguageCode);
        var courseCode = CatalogQueryValidation.Code(query.CourseCode);
        var unitCode = CatalogQueryValidation.Code(query.UnitCode);
        var lessonCode = CatalogQueryValidation.Code(query.LessonCode);
        var activityCode = CatalogQueryValidation.Code(query.ActivityCode);
        var locale = CatalogQueryValidation.Locale(query.Locale);
        return await repository.GetActivityAsync(language, courseCode, unitCode, lessonCode, activityCode, locale, ct)
            ?? throw new NotFoundException("The published curriculum node was not found.");
    }
}
