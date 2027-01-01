using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.LearningLessons.Models;
using Application.LearningLessons.Validation;

namespace Application.LearningLessons.Queries.GetNextLearningLesson;

public sealed class GetNextLearningLessonQueryHandler(ICurrentUser current, ILearningLessonReadRepository repository)
{
    public async Task<LearningLessonNextDto> Handle(GetNextLearningLessonQuery query, CancellationToken ct)
    {
        LearningLessonValidation.Id(query.ProfileId); LearningLessonValidation.OptionalId(query.CourseId);
        return await repository.GetNextAsync(current.UserId, query.ProfileId, query.CourseId, ct)
            ?? throw new NotFoundException("Learning profile or course was not found.");
    }
}
