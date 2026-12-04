using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.LearningTopics.Models;

namespace Application.LearningTopics.Queries.GetLearningTopics;

public sealed class GetLearningTopicsQueryHandler(ILearningTopicRepository repository)
{
    public async Task<IReadOnlyList<LearningTopicSummaryDto>> Handle(GetLearningTopicsQuery query, CancellationToken ct)
    {
        return await repository.GetTopicsAsync(CatalogQueryValidation.Language(query.LanguageCode),
            CatalogQueryValidation.Locale(query.Locale), ct);
    }
}
