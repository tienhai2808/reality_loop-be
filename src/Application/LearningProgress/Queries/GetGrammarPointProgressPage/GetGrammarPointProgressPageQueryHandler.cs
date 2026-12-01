using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.LearningProgress.Models;
using Application.LearningProgress.Validation;

namespace Application.LearningProgress.Queries.GetGrammarPointProgressPage;

public sealed class GetGrammarPointProgressPageQueryHandler(ICurrentUser current, IGrammarPointProgressRepository repository)
{
    public Task<GrammarPointProgressPage> Handle(GetGrammarPointProgressPageQuery query, CancellationToken ct)
    {
        LearningProgressValidation.Id(query.ProfileId);
        LearningProgressValidation.Status(query.Status);
        var cursor = CatalogQueryValidation.Page(query.PageSize, query.After);
        return repository.GetPageAsync(current.UserId, query.ProfileId, query.Status, query.PageSize, cursor, ct);
    }
}
