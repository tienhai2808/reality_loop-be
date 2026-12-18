using Api.Contracts.Pronunciation;
using Api.Contracts.Reading;
using Application.Reading.Commands.CheckReadingPractice;
using Application.Reading.Models;
using Application.Reading.Queries.GetReadingPassage;
using Application.Reading.Queries.GetReadingPassages;
using Application.Reading.Queries.GetReadingQuestions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Api.Controllers;

[Route("languages/{languageCode}/reading-passages")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[RequestSizeLimit(32768)]
[EnableRateLimiting("learning-content")]
public sealed class ReadingController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ReadingPassagePage>> List(string languageCode, [FromQuery] GetReadingPassagesRequest request,
        [FromServices] GetReadingPassagesQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetReadingPassagesQuery(languageCode, request.Locale, request.PageSize, request.After), ct));

    [HttpGet("{passageCode}")]
    public async Task<ActionResult<ReadingPassageDto>> Detail(string languageCode, string passageCode, [FromQuery] CatalogLocaleRequest request,
        [FromServices] GetReadingPassageQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetReadingPassageQuery(languageCode, passageCode, request.Locale), ct));

    [HttpGet("{passageCode}/questions")]
    public async Task<ActionResult<ReadingQuestionPage>> Questions(string languageCode, string passageCode, [FromQuery] GetReadingQuestionsRequest request,
        [FromServices] GetReadingQuestionsQueryHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new GetReadingQuestionsQuery(languageCode, passageCode, request.PassageVersion,
            request.Locale, request.PageSize, request.After), ct));

    [HttpPost("{passageCode}/practice/check")]
    public async Task<ActionResult<ReadingPracticeResultDto>> Check(string languageCode, string passageCode, CheckReadingPracticeRequest request,
        [FromServices] CheckReadingPracticeCommandHandler handler, CancellationToken ct) =>
        Ok(await handler.Handle(new CheckReadingPracticeCommand(languageCode, passageCode, request.PassageVersion, request.Locale,
            request.Answers.Select(answer => answer is null ? null! : new ReadingAnswerInput(answer.QuestionId,
                answer.SelectedOptionIndex, answer.Version, answer.TranslationLocale, answer.TranslationVersion)).ToArray()), ct));
}
