using Application.Common.Models;
using Application.LearningProgress.Models;

namespace Application.Common.Interfaces;

public interface ILearningTopicProgressRepository
{
    Task<LearningTopicProgressSummaryDto> GetSummaryAsync(long userId, long profileId, CancellationToken ct);
    Task<LearningTopicProgressPage> GetPageAsync(long userId, long profileId, int pageSize, CatalogCursor? cursor, CancellationToken ct);
    Task<LearningTopicProgressDto?> GetTopicAsync(long userId, long profileId, long topicId, CancellationToken ct);
}
