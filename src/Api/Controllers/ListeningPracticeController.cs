using Api.Contracts.ListeningPractice;
using Application.ListeningPractice.Commands.AbandonListeningPracticeSession;
using Application.ListeningPractice.Commands.AnswerListeningPracticeQuestion;
using Application.ListeningPractice.Commands.CreateListeningPracticeSession;
using Application.ListeningPractice.Models;
using Application.ListeningPractice.Queries.GetListeningPracticeOptions;
using Application.ListeningPractice.Queries.GetListeningPracticeSession;
using Application.ListeningPractice.Queries.GetListeningPracticeSessions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Api.Controllers;

[Route("learning-profiles/{profileId:long:min(1)}/listening-practice")]
[RequestSizeLimit(4096)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[EnableRateLimiting("learning-profiles")]
public sealed class ListeningPracticeController : ApiControllerBase
{
    [HttpGet("options")]
    public async Task<ActionResult<ListeningPracticeOptionsDto>> Options(long profileId,
        [FromServices] GetListeningPracticeOptionsQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetListeningPracticeOptionsQuery(profileId), ct));

    [HttpPost("sessions")]
    [ProducesResponseType<ListeningPracticeSessionDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<ListeningPracticeSessionDto>> Create(long profileId,
        CreateListeningPracticeSessionRequest request, [FromServices] CreateListeningPracticeSessionCommandHandler handler,
        CancellationToken ct)
    {
        var result = await handler.Handle(new CreateListeningPracticeSessionCommand(profileId, request.RequestId, request.TopicCode,
            request.QuestionCount), ct);
        return CreatedAtAction(nameof(GetById), new { profileId, sessionId = result.Session.Id }, result);
    }

    [HttpGet("sessions")]
    public async Task<ActionResult<ListeningPracticeSessionPage>> List(long profileId,
        [FromQuery] GetListeningPracticeSessionsRequest request, [FromServices] GetListeningPracticeSessionsQueryHandler handler,
        CancellationToken ct) => Ok(await handler.Handle(new GetListeningPracticeSessionsQuery(profileId,
            request.TopicCode, request.Status, request.PageSize, request.Before), ct));

    [HttpGet("sessions/{sessionId:long:min(1)}")]
    public async Task<ActionResult<ListeningPracticeSessionDto>> GetById(long profileId, long sessionId,
        [FromServices] GetListeningPracticeSessionQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetListeningPracticeSessionQuery(profileId, sessionId), ct));

    [HttpPost("sessions/{sessionId:long:min(1)}/items/{sessionItemId:long:min(1)}/answer")]
    public async Task<ActionResult<ListeningPracticeSessionDto>> Answer(long profileId, long sessionId, long sessionItemId,
        AnswerListeningPracticeQuestionRequest request, [FromServices] AnswerListeningPracticeQuestionCommandHandler handler,
        CancellationToken ct) => Ok(await handler.Handle(new AnswerListeningPracticeQuestionCommand(profileId, sessionId,
            sessionItemId, request.SelectedOptionIndex, request.Version), ct));

    [HttpPost("sessions/{sessionId:long:min(1)}/abandon")]
    public async Task<ActionResult<ListeningPracticeSessionDto>> Abandon(long profileId, long sessionId,
        AbandonListeningPracticeSessionRequest request, [FromServices] AbandonListeningPracticeSessionCommandHandler handler,
        CancellationToken ct) => Ok(await handler.Handle(new AbandonListeningPracticeSessionCommand(profileId, sessionId,
            request.Version), ct));
}
