using Application.Common.Interfaces;
using Application.LearningProgress.Models;
using Application.LearningProgress.Validation;

namespace Application.LearningProgress.Queries.GetGrammarProgressSummary;

public sealed class GetGrammarProgressSummaryQueryHandler(ICurrentUser current, IGrammarPointProgressRepository repository)
{
    public Task<GrammarProgressSummaryDto> Handle(GetGrammarProgressSummaryQuery query, CancellationToken ct)
    {
        LearningProgressValidation.Id(query.ProfileId);
        return repository.GetSummaryAsync(current.UserId, query.ProfileId, ct);
    }
}
