using Api.Contracts.ListeningPractice;
using Application.LearningProgress.Models;
using Application.LearningProgress.Queries.GetListeningTopicProgress;
using Application.LearningProgress.Queries.GetListeningTopicProgressPage;
using Application.LearningProgress.Queries.GetListeningTopicProgressSummary;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Api.Controllers;

[Route("learning-profiles/{profileId:long:min(1)}/listening-topic-progress")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[EnableRateLimiting("learning-profiles")]
public sealed class ListeningTopicProgressController : ApiControllerBase
{
    [HttpGet("summary")]
    public async Task<ActionResult<ListeningTopicProgressSummaryDto>> Summary(long profileId,
        [FromServices] GetListeningTopicProgressSummaryQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetListeningTopicProgressSummaryQuery(profileId), ct));

    [HttpGet]
    public async Task<ActionResult<ListeningTopicProgressPage>> List(long profileId, [FromQuery] GetListeningTopicProgressRequest request,
        [FromServices] GetListeningTopicProgressPageQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetListeningTopicProgressPageQuery(profileId, request.PageSize, request.After), ct));

    [HttpGet("{topicId:long:min(1)}")]
    public async Task<ActionResult<ListeningTopicProgressDto>> GetById(long profileId, long topicId,
        [FromServices] GetListeningTopicProgressQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetListeningTopicProgressQuery(profileId, topicId), ct));
}
