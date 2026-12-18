using Api.Contracts.LearningTopicPractice;
using Application.LearningProgress.Models;
using Application.LearningProgress.Queries.GetLearningTopicProgress;
using Application.LearningProgress.Queries.GetLearningTopicProgressPage;
using Application.LearningProgress.Queries.GetLearningTopicProgressSummary;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Api.Controllers;

[Route("learning-profiles/{profileId:long:min(1)}/learning-topic-progress")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[EnableRateLimiting("learning-profiles")]
public sealed class LearningTopicProgressController : ApiControllerBase
{
    [HttpGet("summary")]
    public async Task<ActionResult<LearningTopicProgressSummaryDto>> Summary(long profileId,
        [FromServices] GetLearningTopicProgressSummaryQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetLearningTopicProgressSummaryQuery(profileId), ct));

    [HttpGet]
    public async Task<ActionResult<LearningTopicProgressPage>> List(long profileId, [FromQuery] GetLearningTopicProgressRequest request,
        [FromServices] GetLearningTopicProgressPageQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetLearningTopicProgressPageQuery(profileId, request.PageSize, request.After), ct));

    [HttpGet("{topicId:long:min(1)}")]
    public async Task<ActionResult<LearningTopicProgressDto>> GetById(long profileId, long topicId,
        [FromServices] GetLearningTopicProgressQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetLearningTopicProgressQuery(profileId, topicId), ct));
}
