using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.LearningProgress.Models;
using Application.LearningTopicPractice.Validation;

namespace Application.LearningProgress.Queries.GetLearningTopicProgressPage;

public sealed class GetLearningTopicProgressPageQueryHandler(ICurrentUser current, ILearningTopicProgressRepository repository)
{
    public async Task<LearningTopicProgressPage> Handle(GetLearningTopicProgressPageQuery query, CancellationToken ct)
    {
        LearningTopicPracticeValidation.Id(query.ProfileId);
        var cursor = CatalogQueryValidation.Page(query.PageSize, query.After);
        return await repository.GetPageAsync(current.UserId, query.ProfileId, query.PageSize, cursor, ct);
    }
}
