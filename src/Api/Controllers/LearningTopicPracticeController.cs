using Api.Contracts.LearningTopicPractice;
using Application.LearningTopicPractice.Commands.AbandonLearningTopicPracticeSession;
using Application.LearningTopicPractice.Commands.AnswerLearningTopicPracticeQuestion;
using Application.LearningTopicPractice.Commands.CreateLearningTopicPracticeSession;
using Application.LearningTopicPractice.Models;
using Application.LearningTopicPractice.Queries.GetLearningTopicPracticeOptions;
using Application.LearningTopicPractice.Queries.GetLearningTopicPracticeSession;
using Application.LearningTopicPractice.Queries.GetLearningTopicPracticeSessions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Api.Controllers;

[Route("learning-profiles/{profileId:long:min(1)}/learning-topic-practice")]
[RequestSizeLimit(4096)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[EnableRateLimiting("learning-profiles")]
public sealed class LearningTopicPracticeController : ApiControllerBase
{
    [HttpGet("options")]
    public async Task<ActionResult<LearningTopicPracticeOptionsDto>> Options(long profileId,
        [FromServices] GetLearningTopicPracticeOptionsQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetLearningTopicPracticeOptionsQuery(profileId), ct));

    [HttpPost("sessions")]
    [ProducesResponseType<LearningTopicPracticeSessionDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<LearningTopicPracticeSessionDto>> Create(long profileId,
        CreateLearningTopicPracticeSessionRequest request, [FromServices] CreateLearningTopicPracticeSessionCommandHandler handler,
        CancellationToken ct)
    {
        var result = await handler.Handle(new CreateLearningTopicPracticeSessionCommand(profileId, request.RequestId, request.TopicCode,
            request.QuestionCount), ct);
        return CreatedAtAction(nameof(GetById), new { profileId, sessionId = result.Session.Id }, result);
    }

    [HttpGet("sessions")]
    public async Task<ActionResult<LearningTopicPracticeSessionPage>> List(long profileId,
        [FromQuery] GetLearningTopicPracticeSessionsRequest request, [FromServices] GetLearningTopicPracticeSessionsQueryHandler handler,
        CancellationToken ct) => Ok(await handler.Handle(new GetLearningTopicPracticeSessionsQuery(profileId,
            request.TopicCode, request.Status, request.PageSize, request.Before), ct));

    [HttpGet("sessions/{sessionId:long:min(1)}")]
    public async Task<ActionResult<LearningTopicPracticeSessionDto>> GetById(long profileId, long sessionId,
        [FromServices] GetLearningTopicPracticeSessionQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetLearningTopicPracticeSessionQuery(profileId, sessionId), ct));

    [HttpPost("sessions/{sessionId:long:min(1)}/items/{sessionItemId:long:min(1)}/answer")]
    public async Task<ActionResult<LearningTopicPracticeSessionDto>> Answer(long profileId, long sessionId, long sessionItemId,
        AnswerLearningTopicPracticeQuestionRequest request, [FromServices] AnswerLearningTopicPracticeQuestionCommandHandler handler,
        CancellationToken ct) => Ok(await handler.Handle(new AnswerLearningTopicPracticeQuestionCommand(profileId, sessionId,
            sessionItemId, request.SelectedOptionIndex, request.Version), ct));

    [HttpPost("sessions/{sessionId:long:min(1)}/abandon")]
    public async Task<ActionResult<LearningTopicPracticeSessionDto>> Abandon(long profileId, long sessionId,
        AbandonLearningTopicPracticeSessionRequest request, [FromServices] AbandonLearningTopicPracticeSessionCommandHandler handler,
        CancellationToken ct) => Ok(await handler.Handle(new AbandonLearningTopicPracticeSessionCommand(profileId, sessionId,
            request.Version), ct));
}
