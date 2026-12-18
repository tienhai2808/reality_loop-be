using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.LearningProgress.Models;
using Application.ListeningPractice.Validation;

namespace Application.LearningProgress.Queries.GetListeningTopicProgressPage;

public sealed class GetListeningTopicProgressPageQueryHandler(ICurrentUser current, IListeningTopicProgressRepository repository)
{
    public async Task<ListeningTopicProgressPage> Handle(GetListeningTopicProgressPageQuery query, CancellationToken ct)
    {
        ListeningPracticeValidation.Id(query.ProfileId);
        var cursor = CatalogQueryValidation.Page(query.PageSize, query.After);
        return await repository.GetPageAsync(current.UserId, query.ProfileId, query.PageSize, cursor, ct);
    }
}
