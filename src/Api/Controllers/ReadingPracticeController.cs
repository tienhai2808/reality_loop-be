using Api.Contracts.ReadingPractice;
using Application.ReadingPractice.Commands.AbandonReadingPracticeSession;
using Application.ReadingPractice.Commands.AnswerReadingPracticeQuestion;
using Application.ReadingPractice.Commands.CreateReadingPracticeSession;
using Application.ReadingPractice.Models;
using Application.ReadingPractice.Queries.GetReadingPracticeOptions;
using Application.ReadingPractice.Queries.GetReadingPracticeSession;
using Application.ReadingPractice.Queries.GetReadingPracticeSessions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Api.Controllers;

[Route("learning-profiles/{profileId:long:min(1)}/reading-practice")]
[RequestSizeLimit(4096)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[EnableRateLimiting("learning-profiles")]
public sealed class ReadingPracticeController : ApiControllerBase
{
    [HttpGet("options")]
    public async Task<ActionResult<ReadingPracticeOptionsDto>> Options(long profileId, [FromQuery] GetReadingPracticeOptionsRequest request,
        [FromServices] GetReadingPracticeOptionsQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetReadingPracticeOptionsQuery(profileId, request.PageSize, request.After), ct));

    [HttpPost("sessions")]
    [ProducesResponseType<ReadingPracticeSessionDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<ReadingPracticeSessionDto>> Create(long profileId,
        CreateReadingPracticeSessionRequest request, [FromServices] CreateReadingPracticeSessionCommandHandler handler,
        CancellationToken ct)
    {
        var result = await handler.Handle(new CreateReadingPracticeSessionCommand(profileId, request.RequestId, request.PassageCode,
            request.PassageVersion, request.QuestionCount), ct);
        return CreatedAtAction(nameof(GetById), new { profileId, sessionId = result.Session.Id }, result);
    }

    [HttpGet("sessions")]
    public async Task<ActionResult<ReadingPracticeSessionPage>> List(long profileId,
        [FromQuery] GetReadingPracticeSessionsRequest request, [FromServices] GetReadingPracticeSessionsQueryHandler handler,
        CancellationToken ct) => Ok(await handler.Handle(new GetReadingPracticeSessionsQuery(profileId,
            request.PassageCode, request.Status, request.PageSize, request.Before), ct));

    [HttpGet("sessions/{sessionId:long:min(1)}")]
    public async Task<ActionResult<ReadingPracticeSessionDto>> GetById(long profileId, long sessionId,
        [FromServices] GetReadingPracticeSessionQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetReadingPracticeSessionQuery(profileId, sessionId), ct));

    [HttpPost("sessions/{sessionId:long:min(1)}/items/{sessionItemId:long:min(1)}/answer")]
    public async Task<ActionResult<ReadingPracticeSessionDto>> Answer(long profileId, long sessionId, long sessionItemId,
        AnswerReadingPracticeQuestionRequest request, [FromServices] AnswerReadingPracticeQuestionCommandHandler handler,
        CancellationToken ct) => Ok(await handler.Handle(new AnswerReadingPracticeQuestionCommand(profileId, sessionId,
            sessionItemId, request.SelectedOptionIndex, request.Version), ct));

    [HttpPost("sessions/{sessionId:long:min(1)}/abandon")]
    public async Task<ActionResult<ReadingPracticeSessionDto>> Abandon(long profileId, long sessionId,
        AbandonReadingPracticeSessionRequest request, [FromServices] AbandonReadingPracticeSessionCommandHandler handler,
        CancellationToken ct) => Ok(await handler.Handle(new AbandonReadingPracticeSessionCommand(profileId, sessionId,
            request.Version), ct));
}
