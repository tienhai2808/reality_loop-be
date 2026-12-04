using Api.Contracts.LearningTopics;
using Api.Contracts.Pronunciation;
using Application.LearningTopics.Commands.CheckLearningTopicPractice;
using Application.LearningTopics.Commands.CreateLearningTopicPractice;
using Application.LearningTopics.Models;
using Application.LearningTopics.Queries.GetLearningTopic;
using Application.LearningTopics.Queries.GetLearningTopicItems;
using Application.LearningTopics.Queries.GetLearningTopics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Api.Controllers;

[Route("languages/{languageCode}/learning-topics")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[RequestSizeLimit(8192)]
[EnableRateLimiting("learning-content")]
public sealed class LearningTopicsController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<LearningTopicSummaryDto>>> List(string languageCode,
        [FromQuery] CatalogLocaleRequest request, [FromServices] GetLearningTopicsQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetLearningTopicsQuery(languageCode, request.Locale), ct));

    [HttpGet("{topicCode}")]
    public async Task<ActionResult<LearningTopicDto>> Detail(string languageCode, string topicCode,
        [FromQuery] CatalogLocaleRequest request, [FromServices] GetLearningTopicQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetLearningTopicQuery(languageCode, topicCode, request.Locale), ct));

    [HttpGet("{topicCode}/items")]
    public async Task<ActionResult<LearningTopicItemPage>> Items(string languageCode, string topicCode,
        [FromQuery] GetLearningTopicItemsRequest request, [FromServices] GetLearningTopicItemsQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetLearningTopicItemsQuery(languageCode, topicCode, request.PageSize, request.After), ct));

    [HttpPost("{topicCode}/practice")]
    public async Task<ActionResult<LearningTopicPracticeDto>> Practice(string languageCode, string topicCode,
        CreateLearningTopicPracticeRequest request, [FromServices] CreateLearningTopicPracticeCommandHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new CreateLearningTopicPracticeCommand(languageCode, topicCode, request.QuestionCount), ct));

    [HttpPost("{topicCode}/practice/check")]
    public async Task<ActionResult<LearningTopicPracticeResultDto>> Check(string languageCode, string topicCode,
        CheckLearningTopicPracticeRequest request, [FromServices] CheckLearningTopicPracticeCommandHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new CheckLearningTopicPracticeCommand(languageCode, topicCode,
            request.Answers.Select(answer => answer is null ? null! : new LearningTopicAnswerInput(answer.ItemId, answer.Answer,
                answer.Version, answer.VocabularyVersion)).ToArray()), ct));
}
