using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Today.Models;

namespace Application.Today.Queries.GetToday;

public sealed class GetTodayQueryHandler(ICurrentUser current, ITodayReadRepository repository, TimeProvider clock)
{
    public async Task<TodayOverviewDto> Handle(GetTodayQuery query, CancellationToken ct)
    {
        if (query.ProfileId <= 0) throw new RequestValidationException("A positive learning profile ID is required.");
        if (query.ContinueLimit is < 1 or > 20)
            throw new RequestValidationException("Continue limit must be between 1 and 20.");
        var asOf = clock.GetUtcNow().ToUniversalTime();
        return await repository.GetAsync(current.UserId, query.ProfileId, query.ContinueLimit, asOf, ct)
            ?? throw new NotFoundException("Learning profile was not found.");
    }
}
