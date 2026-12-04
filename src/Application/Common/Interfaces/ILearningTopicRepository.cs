using Application.Common.Models;
using Application.LearningTopics.Models;

namespace Application.Common.Interfaces;

public interface ILearningTopicRepository
{
    Task<IReadOnlyList<LearningTopicSummaryDto>> GetTopicsAsync(string language, string locale, CancellationToken ct);
    Task<LearningTopicDto?> GetTopicAsync(string language, string code, string locale, CancellationToken ct);
    Task<LearningTopicItemPage> GetItemsAsync(string language, string code, int pageSize, CatalogCursor? cursor, CancellationToken ct);
    Task<IReadOnlyList<LearningTopicPracticeCandidate>> SampleAsync(string language, string code, int count, CancellationToken ct);
    Task<IReadOnlyList<LearningTopicPracticeCandidate>> GetAnswersAsync(string language, string code, long[] itemIds, CancellationToken ct);
}
