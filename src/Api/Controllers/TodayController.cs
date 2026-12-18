using Api.Contracts.Today;
using Application.Today.Models;
using Application.Today.Queries.GetToday;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Api.Controllers;

[Route("learning-profiles/{profileId:long:min(1)}/today")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[EnableRateLimiting("learning-profiles")]
public sealed class TodayController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<TodayOverviewDto>> Get(long profileId, [FromQuery] GetTodayRequest request,
        [FromServices] GetTodayQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetTodayQuery(profileId, request.ContinueLimit), ct));
}
