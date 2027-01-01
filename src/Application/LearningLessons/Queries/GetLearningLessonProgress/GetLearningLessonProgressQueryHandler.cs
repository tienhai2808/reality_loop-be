using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.LearningLessons.Models;
using Application.LearningLessons.Validation;

namespace Application.LearningLessons.Queries.GetLearningLessonProgress;

public sealed class GetLearningLessonProgressQueryHandler(ICurrentUser current, ILearningLessonReadRepository repository)
{
    public Task<LearningLessonProgressPage> Handle(GetLearningLessonProgressQuery query, CancellationToken ct)
    {
        LearningLessonValidation.Id(query.ProfileId); LearningLessonValidation.OptionalId(query.CourseId); LearningLessonValidation.OptionalId(query.UnitId);
        var cursor = LearningLessonValidation.Page(query.PageSize, query.After);
        return repository.GetProgressAsync(current.UserId, query.ProfileId, query.CourseId, query.UnitId, query.PageSize, cursor, ct);
    }
}
