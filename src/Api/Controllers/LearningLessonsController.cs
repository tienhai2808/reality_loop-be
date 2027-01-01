using Api.Contracts.LearningLessons;
using Application.LearningLessons.Commands.AbandonLearningLessonSession;
using Application.LearningLessons.Commands.CompleteLearningLessonActivity;
using Application.LearningLessons.Commands.StartLearningLesson;
using Application.LearningLessons.Models;
using Application.LearningLessons.Queries.GetLearningLessonProgress;
using Application.LearningLessons.Queries.GetLearningLessonProgressDetail;
using Application.LearningLessons.Queries.GetLearningLessonProgressSummary;
using Application.LearningLessons.Queries.GetLearningLessonSession;
using Application.LearningLessons.Queries.GetLearningLessonSessions;
using Application.LearningLessons.Queries.GetNextLearningLesson;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Api.Controllers;

[Route("learning-profiles/{profileId:long:min(1)}/learning-lessons")]
[RequestSizeLimit(4096)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[EnableRateLimiting("learning-profiles")]
public sealed class LearningLessonsController : ApiControllerBase
{
    [HttpPost("sessions")]
    [ProducesResponseType<LearningLessonSessionDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<LearningLessonSessionDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<LearningLessonSessionDto>> Start(long profileId, StartLearningLessonRequest request,
        [FromServices] StartLearningLessonCommandHandler handler, CancellationToken ct)
    {
        var result = await handler.Handle(new StartLearningLessonCommand(profileId, request.LessonId, request.LessonVersion, request.RequestId), ct);
        return result.IsCreated ? CreatedAtAction(nameof(GetById), new { profileId, sessionId = result.Session.Session.Id }, result.Session) : Ok(result.Session);
    }

    [HttpGet("sessions/{sessionId:long:min(1)}")]
    public async Task<ActionResult<LearningLessonSessionDto>> GetById(long profileId, long sessionId,
        [FromServices] GetLearningLessonSessionQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetLearningLessonSessionQuery(profileId, sessionId), ct));

    [HttpGet("sessions")]
    public async Task<ActionResult<LearningLessonSessionPage>> Sessions(long profileId, [FromQuery] GetLearningLessonSessionsRequest request,
        [FromServices] GetLearningLessonSessionsQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetLearningLessonSessionsQuery(profileId, request.LessonId, request.Status, request.PageSize, request.Before), ct));

    [HttpPost("sessions/{sessionId:long:min(1)}/items/{itemId:long:min(1)}/complete")]
    public async Task<ActionResult<LearningLessonSessionDto>> Complete(long profileId, long sessionId, long itemId, CompleteLearningLessonActivityRequest request,
        [FromServices] CompleteLearningLessonActivityCommandHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new CompleteLearningLessonActivityCommand(profileId, sessionId, itemId, request.Version, request.ResultId, request.CharacterId), ct));

    [HttpPost("sessions/{sessionId:long:min(1)}/abandon")]
    public async Task<ActionResult<LearningLessonSessionSummaryDto>> Abandon(long profileId, long sessionId, AbandonLearningLessonSessionRequest request,
        [FromServices] AbandonLearningLessonSessionCommandHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new AbandonLearningLessonSessionCommand(profileId, sessionId, request.Version), ct));

    [HttpGet("progress")]
    public async Task<ActionResult<LearningLessonProgressPage>> Progress(long profileId, [FromQuery] GetLearningLessonProgressRequest request,
        [FromServices] GetLearningLessonProgressQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetLearningLessonProgressQuery(profileId, request.CourseId, request.UnitId, request.PageSize, request.After), ct));

    [HttpGet("progress/summary")]
    public async Task<ActionResult<LearningLessonProgressSummaryDto>> Summary(long profileId, [FromQuery] GetLearningLessonSummaryRequest request,
        [FromServices] GetLearningLessonProgressSummaryQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetLearningLessonProgressSummaryQuery(profileId, request.CourseId, request.UnitId), ct));

    [HttpGet("progress/{lessonId:long:min(1)}")]
    public async Task<ActionResult<LearningLessonProgressDto>> Detail(long profileId, long lessonId,
        [FromServices] GetLearningLessonProgressDetailQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetLearningLessonProgressDetailQuery(profileId, lessonId), ct));

    [HttpGet("next")]
    public async Task<ActionResult<LearningLessonNextDto>> Next(long profileId, [FromQuery] GetLearningLessonCourseScopeRequest request,
        [FromServices] GetNextLearningLessonQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetNextLearningLessonQuery(profileId, request.CourseId), ct));
}
