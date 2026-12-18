using Application.Today.Models;

namespace Application.Common.Interfaces;

public interface ITodayReadRepository
{
    Task<TodayOverviewDto?> GetAsync(long userId, long profileId, int continueLimit, DateTimeOffset asOf, CancellationToken ct);
}
