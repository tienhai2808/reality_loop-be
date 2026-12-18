using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.LearningProgress.Models;
using Application.LearningTopicPractice.Validation;

namespace Application.LearningProgress.Queries.GetLearningTopicProgressSummary;

public sealed class GetLearningTopicProgressSummaryQueryHandler(ICurrentUser current, ILearningTopicProgressRepository repository)
{
    public async Task<LearningTopicProgressSummaryDto> Handle(GetLearningTopicProgressSummaryQuery query, CancellationToken ct)
    {
        LearningTopicPracticeValidation.Id(query.ProfileId);
        return await repository.GetSummaryAsync(current.UserId, query.ProfileId, ct);
    }
}
