using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.LearningLessons.Models;
using Application.LearningLessons.Validation;

namespace Application.LearningLessons.Queries.GetLearningLessonSession;

public sealed class GetLearningLessonSessionQueryHandler(ICurrentUser current, ILearningLessonRepository repository)
{
    public async Task<LearningLessonSessionDto> Handle(GetLearningLessonSessionQuery query, CancellationToken ct)
    {
        LearningLessonValidation.Id(query.ProfileId); LearningLessonValidation.Id(query.SessionId);
        var session = await repository.FindOwnedAsync(current.UserId, query.ProfileId, query.SessionId, ct)
            ?? throw new NotFoundException("Lesson session was not found.");
        var plan = await repository.GetPlanAsync(current.UserId, query.ProfileId, session.LearningLessonId, session.ExplanationLanguage, ct);
        return LearningLessonSessionDto.From(session, plan);
    }
}
