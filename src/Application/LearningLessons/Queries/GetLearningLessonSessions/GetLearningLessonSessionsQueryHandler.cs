using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.LearningLessons.Models;
using Application.LearningLessons.Validation;

namespace Application.LearningLessons.Queries.GetLearningLessonSessions;

public sealed class GetLearningLessonSessionsQueryHandler(ICurrentUser current, ILearningLessonRepository repository)
{
    public Task<LearningLessonSessionPage> Handle(GetLearningLessonSessionsQuery query, CancellationToken ct)
    {
        LearningLessonValidation.Id(query.ProfileId); LearningLessonValidation.OptionalId(query.LessonId); LearningLessonValidation.Status(query.Status);
        var cursor = LearningLessonValidation.Page(query.PageSize, query.Before);
        return repository.GetPageAsync(current.UserId, query.ProfileId, query.LessonId, query.Status, query.PageSize, cursor, ct);
    }
}
