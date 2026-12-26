using Api.Contracts.Curriculum;
using Api.Contracts.Pronunciation;
using Application.Curriculum.Models;
using Application.Curriculum.Queries.GetLearningCourses;
using Application.Curriculum.Queries.GetLearningCourse;
using Application.Curriculum.Queries.GetLearningUnits;
using Application.Curriculum.Queries.GetLearningUnit;
using Application.Curriculum.Queries.GetLearningLessons;
using Application.Curriculum.Queries.GetLearningLesson;
using Application.Curriculum.Queries.GetLearningLessonActivities;
using Application.Curriculum.Queries.GetLearningLessonActivity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Api.Controllers;

[Route("languages/{languageCode}/learning-courses")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[EnableRateLimiting("learning-content")]
public sealed class CurriculumController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<CurriculumPage<LearningCourseSummaryDto>>> Courses(string languageCode,
        [FromQuery] GetCurriculumPageRequest request,
        [FromServices] GetLearningCoursesQueryHandler handler,
        CancellationToken ct) =>
        Ok(await handler.Handle(new GetLearningCoursesQuery(languageCode, request.Locale, request.PageSize, request.After), ct));

    [HttpGet("{courseCode}")]
    public async Task<ActionResult<LearningCourseDto>> Course(string languageCode,
        string courseCode,
        [FromQuery] CatalogLocaleRequest request,
        [FromServices] GetLearningCourseQueryHandler handler,
        CancellationToken ct) =>
        Ok(await handler.Handle(new GetLearningCourseQuery(languageCode, courseCode, request.Locale), ct));

    [HttpGet("{courseCode}/units")]
    public async Task<ActionResult<CurriculumPage<LearningUnitSummaryDto>>> Units(string languageCode,
        string courseCode,
        [FromQuery] GetCurriculumPageRequest request,
        [FromServices] GetLearningUnitsQueryHandler handler,
        CancellationToken ct) =>
        Ok(await handler.Handle(new GetLearningUnitsQuery(languageCode, courseCode, request.Locale, request.PageSize, request.After), ct));

    [HttpGet("{courseCode}/units/{unitCode}")]
    public async Task<ActionResult<LearningUnitDto>> Unit(string languageCode,
        string courseCode,
        string unitCode,
        [FromQuery] CatalogLocaleRequest request,
        [FromServices] GetLearningUnitQueryHandler handler,
        CancellationToken ct) =>
        Ok(await handler.Handle(new GetLearningUnitQuery(languageCode, courseCode, unitCode, request.Locale), ct));

    [HttpGet("{courseCode}/units/{unitCode}/lessons")]
    public async Task<ActionResult<CurriculumPage<LearningLessonSummaryDto>>> Lessons(string languageCode,
        string courseCode,
        string unitCode,
        [FromQuery] GetCurriculumPageRequest request,
        [FromServices] GetLearningLessonsQueryHandler handler,
        CancellationToken ct) =>
        Ok(await handler.Handle(new GetLearningLessonsQuery(languageCode, courseCode, unitCode, request.Locale, request.PageSize, request.After), ct));

    [HttpGet("{courseCode}/units/{unitCode}/lessons/{lessonCode}")]
    public async Task<ActionResult<LearningLessonDto>> Lesson(string languageCode,
        string courseCode,
        string unitCode,
        string lessonCode,
        [FromQuery] CatalogLocaleRequest request,
        [FromServices] GetLearningLessonQueryHandler handler,
        CancellationToken ct) =>
        Ok(await handler.Handle(new GetLearningLessonQuery(languageCode, courseCode, unitCode, lessonCode, request.Locale), ct));

    [HttpGet("{courseCode}/units/{unitCode}/lessons/{lessonCode}/activities")]
    public async Task<ActionResult<CurriculumPage<LearningLessonActivityDto>>> LessonActivities(string languageCode,
        string courseCode,
        string unitCode,
        string lessonCode,
        [FromQuery] GetCurriculumPageRequest request,
        [FromServices] GetLearningLessonActivitiesQueryHandler handler,
        CancellationToken ct) =>
        Ok(await handler.Handle(new GetLearningLessonActivitiesQuery(languageCode, courseCode, unitCode, lessonCode, request.Locale, request.PageSize, request.After), ct));

    [HttpGet("{courseCode}/units/{unitCode}/lessons/{lessonCode}/activities/{activityCode}")]
    public async Task<ActionResult<LearningLessonActivityDto>> LessonActivity(string languageCode,
        string courseCode,
        string unitCode,
        string lessonCode,
        string activityCode,
        [FromQuery] CatalogLocaleRequest request,
        [FromServices] GetLearningLessonActivityQueryHandler handler,
        CancellationToken ct) =>
        Ok(await handler.Handle(new GetLearningLessonActivityQuery(languageCode, courseCode, unitCode, lessonCode, activityCode, request.Locale), ct));
}
