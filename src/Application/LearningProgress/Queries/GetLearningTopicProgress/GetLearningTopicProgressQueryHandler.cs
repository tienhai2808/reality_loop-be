using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.LearningProgress.Models;
using Application.LearningTopicPractice.Validation;

namespace Application.LearningProgress.Queries.GetLearningTopicProgress;

public sealed class GetLearningTopicProgressQueryHandler(ICurrentUser current, ILearningTopicProgressRepository repository)
{
    public async Task<LearningTopicProgressDto> Handle(GetLearningTopicProgressQuery query, CancellationToken ct)
    {
        LearningTopicPracticeValidation.Id(query.ProfileId);
        LearningTopicPracticeValidation.Id(query.TopicId);
        return await repository.GetTopicAsync(current.UserId, query.ProfileId, query.TopicId, ct)
            ?? throw new NotFoundException("Learning profile or topic was not found.");
    }
}
