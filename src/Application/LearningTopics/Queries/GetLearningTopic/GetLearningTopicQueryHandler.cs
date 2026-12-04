using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.LearningTopics.Models;

namespace Application.LearningTopics.Queries.GetLearningTopic;

public sealed class GetLearningTopicQueryHandler(ILearningTopicRepository repository)
{
    public async Task<LearningTopicDto> Handle(GetLearningTopicQuery query, CancellationToken ct)
    {
        return await repository.GetTopicAsync(CatalogQueryValidation.Language(query.LanguageCode),
            CatalogQueryValidation.Code(query.TopicCode), CatalogQueryValidation.Locale(query.Locale), ct)
            ?? throw new NotFoundException("Learning topic was not found.");
    }
}
