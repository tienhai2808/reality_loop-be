using Application.Common.Models;
using Application.LearningProgress.Models;

namespace Application.Common.Interfaces;

public interface IListeningTopicProgressRepository
{
    Task<ListeningTopicProgressSummaryDto> GetSummaryAsync(long userId, long profileId, CancellationToken ct);
    Task<ListeningTopicProgressPage> GetPageAsync(long userId, long profileId, int pageSize, CatalogCursor? cursor, CancellationToken ct);
    Task<ListeningTopicProgressDto?> GetTopicAsync(long userId, long profileId, long topicId, CancellationToken ct);
}
