using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.LearningLessons.Models;
using Application.LearningLessons.Validation;

namespace Application.LearningLessons.Queries.GetLearningLessonProgressDetail;

public sealed class GetLearningLessonProgressDetailQueryHandler(ICurrentUser current, ILearningLessonReadRepository repository)
{
    public async Task<LearningLessonProgressDto> Handle(GetLearningLessonProgressDetailQuery query, CancellationToken ct)
    {
        LearningLessonValidation.Id(query.ProfileId); LearningLessonValidation.Id(query.LessonId);
        return await repository.GetProgressDetailAsync(current.UserId, query.ProfileId, query.LessonId, ct)
            ?? throw new NotFoundException("Published lesson was not found.");
    }
}
