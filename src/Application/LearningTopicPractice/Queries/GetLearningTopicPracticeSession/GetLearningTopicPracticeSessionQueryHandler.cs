using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.LearningTopicPractice.Models;
using Application.LearningTopicPractice.Validation;

namespace Application.LearningTopicPractice.Queries.GetLearningTopicPracticeSession;

public sealed class GetLearningTopicPracticeSessionQueryHandler(ICurrentUser current, ILearningTopicPracticeRepository repository)
{
    public async Task<LearningTopicPracticeSessionDto> Handle(GetLearningTopicPracticeSessionQuery query, CancellationToken ct)
    {
        LearningTopicPracticeValidation.Id(query.ProfileId);
        LearningTopicPracticeValidation.Id(query.SessionId);
        var session = await repository.FindOwnedAsync(current.UserId, query.ProfileId, query.SessionId, ct)
            ?? throw new NotFoundException("Practice session was not found.");
        return LearningTopicPracticeSessionDto.From(session);
    }
}
