using Application.Common.Models;
using Application.LearningProgress.Models;
using Domain.LearningProgress;

namespace Application.Common.Interfaces;

public interface IGrammarPointProgressRepository
{
    Task<GrammarProgressSummaryDto> GetSummaryAsync(long userId, long profileId, CancellationToken ct);
    Task<GrammarPointProgressPage> GetPageAsync(long userId, long profileId, GrammarPointLearningState? status,
        int pageSize, CatalogCursor? cursor, CancellationToken ct);
    Task<GrammarPointProgressDto?> GetPointAsync(long userId, long profileId, long pointId, CancellationToken ct);
    Task<GrammarPointProgressContext?> FindContextAsync(long userId, long profileId, long pointId, CancellationToken ct);
    Task SaveAsync(long userId, GrammarPointProgress progress, long expectedVersion, CancellationToken ct);
}
