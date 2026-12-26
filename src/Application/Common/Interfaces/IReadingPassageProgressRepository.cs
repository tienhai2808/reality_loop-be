using Application.Common.Models;
using Application.LearningProgress.Models;

namespace Application.Common.Interfaces;

public interface IReadingPassageProgressRepository
{
    Task<ReadingPassageProgressSummaryDto> GetSummaryAsync(long userId, long profileId, CancellationToken ct);
    Task<ReadingPassageProgressPage> GetPageAsync(long userId, long profileId, int pageSize, CatalogCursor? cursor, CancellationToken ct);
    Task<ReadingPassageProgressDto?> GetPassageAsync(long userId, long profileId, long passageId, CancellationToken ct);
}
