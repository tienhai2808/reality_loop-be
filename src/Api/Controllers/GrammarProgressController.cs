using Api.Contracts.LearningProgress;
using Application.LearningProgress.Commands.RecordGrammarPointProgress;
using Application.LearningProgress.Models;
using Application.LearningProgress.Queries.GetGrammarPointProgress;
using Application.LearningProgress.Queries.GetGrammarPointProgressPage;
using Application.LearningProgress.Queries.GetGrammarProgressSummary;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Api.Controllers;

[Route("learning-profiles/{profileId:long:min(1)}")]
[RequestSizeLimit(4096)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[EnableRateLimiting("learning-profiles")]
public sealed class GrammarProgressController : ApiControllerBase
{
    [HttpGet("grammar-progress")]
    public async Task<ActionResult<GrammarProgressSummaryDto>> Summary(long profileId,
        [FromServices] GetGrammarProgressSummaryQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetGrammarProgressSummaryQuery(profileId), ct));

    [HttpGet("grammar-points/progress")]
    public async Task<ActionResult<GrammarPointProgressPage>> List(long profileId,
        [FromQuery] GetGrammarPointProgressPageRequest request,
        [FromServices] GetGrammarPointProgressPageQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetGrammarPointProgressPageQuery(profileId, request.Status, request.PageSize, request.After), ct));

    [HttpGet("grammar-points/{pointId:long:min(1)}/progress")]
    public async Task<ActionResult<GrammarPointProgressDto>> GetByPoint(long profileId, long pointId,
        [FromServices] GetGrammarPointProgressQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetGrammarPointProgressQuery(profileId, pointId), ct));

    [HttpPost("grammar-points/{pointId:long:min(1)}/progress")]
    public async Task<ActionResult<GrammarPointProgressDto>> Record(long profileId, long pointId,
        RecordGrammarPointProgressRequest request, [FromServices] RecordGrammarPointProgressCommandHandler handler,
        CancellationToken ct) => Ok(await handler.Handle(new RecordGrammarPointProgressCommand(profileId, pointId,
            request.Action, request.Version), ct));
}
