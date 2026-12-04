using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.LearningTopics.Models;

namespace Application.LearningTopics.Queries.GetLearningTopicItems;

public sealed class GetLearningTopicItemsQueryHandler(ILearningTopicRepository repository)
{
    public async Task<LearningTopicItemPage> Handle(GetLearningTopicItemsQuery query, CancellationToken ct)
    {
        return await repository.GetItemsAsync(CatalogQueryValidation.Language(query.LanguageCode),
            CatalogQueryValidation.Code(query.TopicCode), query.PageSize, CatalogQueryValidation.Page(query.PageSize, query.After), ct);
    }
}
