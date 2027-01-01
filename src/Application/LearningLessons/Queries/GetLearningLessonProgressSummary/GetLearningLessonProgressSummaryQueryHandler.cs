using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.LearningLessons.Models;
using Application.LearningLessons.Validation;

namespace Application.LearningLessons.Queries.GetLearningLessonProgressSummary;

public sealed class GetLearningLessonProgressSummaryQueryHandler(ICurrentUser current, ILearningLessonReadRepository repository)
{
    public async Task<LearningLessonProgressSummaryDto> Handle(GetLearningLessonProgressSummaryQuery query, CancellationToken ct)
    {
        LearningLessonValidation.Id(query.ProfileId); LearningLessonValidation.OptionalId(query.CourseId); LearningLessonValidation.OptionalId(query.UnitId);
        return await repository.GetSummaryAsync(current.UserId, query.ProfileId, query.CourseId, query.UnitId, ct)
            ?? throw new NotFoundException("Learning profile or course was not found.");
    }
}
