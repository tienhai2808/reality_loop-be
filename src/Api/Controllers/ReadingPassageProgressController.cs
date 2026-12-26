using Api.Contracts.ReadingPractice;
using Application.LearningProgress.Models;
using Application.LearningProgress.Queries.GetReadingPassageProgress;
using Application.LearningProgress.Queries.GetReadingPassageProgressPage;
using Application.LearningProgress.Queries.GetReadingPassageProgressSummary;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Api.Controllers;

[Route("learning-profiles/{profileId:long:min(1)}/reading-passage-progress")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[EnableRateLimiting("learning-profiles")]
public sealed class ReadingPassageProgressController : ApiControllerBase
{
    [HttpGet("summary")]
    public async Task<ActionResult<ReadingPassageProgressSummaryDto>> Summary(long profileId,
        [FromServices] GetReadingPassageProgressSummaryQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetReadingPassageProgressSummaryQuery(profileId), ct));

    [HttpGet]
    public async Task<ActionResult<ReadingPassageProgressPage>> List(long profileId, [FromQuery] GetReadingPassageProgressRequest request,
        [FromServices] GetReadingPassageProgressPageQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetReadingPassageProgressPageQuery(profileId, request.PageSize, request.After), ct));

    [HttpGet("{passageId:long:min(1)}")]
    public async Task<ActionResult<ReadingPassageProgressDto>> GetById(long profileId, long passageId,
        [FromServices] GetReadingPassageProgressQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetReadingPassageProgressQuery(profileId, passageId), ct));
}
