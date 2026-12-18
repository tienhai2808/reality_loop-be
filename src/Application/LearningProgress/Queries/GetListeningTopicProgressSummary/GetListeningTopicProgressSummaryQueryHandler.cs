using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.LearningProgress.Models;
using Application.ListeningPractice.Validation;

namespace Application.LearningProgress.Queries.GetListeningTopicProgressSummary;

public sealed class GetListeningTopicProgressSummaryQueryHandler(ICurrentUser current, IListeningTopicProgressRepository repository)
{
    public async Task<ListeningTopicProgressSummaryDto> Handle(GetListeningTopicProgressSummaryQuery query, CancellationToken ct)
    {
        ListeningPracticeValidation.Id(query.ProfileId);
        return await repository.GetSummaryAsync(current.UserId, query.ProfileId, ct);
    }
}
