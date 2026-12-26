using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Common.Interfaces;
using Application.Curriculum.Models;
using Domain.Curriculum;
using Domain.WritingSystems;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Curriculum.Tests;

internal sealed class ApiChecks(HttpClient client, SqlCommandCounter counter)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };
    private static readonly string[] Routes = [ApiFixture.Root(), ApiFixture.Course(), ApiFixture.Course() + "/units", ApiFixture.Unit(),
        ApiFixture.Unit() + "/lessons", ApiFixture.Lesson(), ApiFixture.Lesson() + "/activities", ApiFixture.Activity("step-0")];

    internal static async Task RunAsync(string database)
    {
        await using var app = TestApiHost.Build(database);
        await app.StartAsync();
        using var client = TestApiHost.Client(app);
        var checks = new ApiChecks(client, app.Services.GetRequiredService<SqlCommandCounter>());
        using (await checks.Get(ApiFixture.Root(), queries: 2)) { }
        var fixture = new ApiFixture();
        await using (var scope = app.Services.CreateAsyncScope())
            await fixture.Seed(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>(), app.Services.GetRequiredService<TestClock>().GetUtcNow());
        var fingerprint = await Fingerprint(database);
        await checks.Catalog();
        Check.That(fingerprint == await Fingerprint(database), "Catalog/detail/activity GETs leave every table unchanged.");
        await checks.Publication(app.Services, fixture);
        await checks.Translations(app.Services, fixture);
        await checks.Readiness(app.Services, fixture);
        await checks.Snapshot(app.Services, fixture, database);
        await checks.WritingPool(app.Services, fixture);
        await checks.MaximumPage(app.Services, fixture);
        await app.StopAsync();
        await using var limited = TestApiHost.Build(database, 1);
        await limited.StartAsync();
        using var rateClient = TestApiHost.Client(limited);
        var rate = new ApiChecks(rateClient, limited.Services.GetRequiredService<SqlCommandCounter>());
        using (await rate.Get(ApiFixture.Course())) { }
        using (var response = await rate.Get(ApiFixture.Course(), 429, 0))
            Check.That(response.Headers.RetryAfter is not null, "Learning-content rate limiting includes Retry-After and runs before DB.");
        await limited.StopAsync();
    }

    private async Task<HttpResponseMessage> Get(string path, int status = 200, int queries = 1, string user = "a", bool changeSource = false)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        if (user != "none") request.Headers.Authorization = new("Bearer", "curriculum-test-" + user);
        if (changeSource) request.Headers.Add("X-Test-Source-Change", "yes");
        var key = Guid.NewGuid().ToString("N"); request.Headers.Add("X-Test-Query", key);
        var response = await client.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();
        Check.That((int)response.StatusCode == status, $"GET {path}: expected {status}, got {(int)response.StatusCode}: {body}");
        Check.That(counter.Count(key) == queries, $"SQL budget: expected {queries}, got {counter.Count(key)}.\n{counter.Sql(key)}");
        if (response.IsSuccessStatusCode) Check.That(response.Headers.CacheControl?.NoStore == true, "Curriculum GETs use no-store.");
        return response;
    }
    private static async Task<T> Read<T>(HttpResponseMessage response)
    { using (response) return (await response.Content.ReadFromJsonAsync<T>(Json))!; }

    private async Task Catalog()
    {
        foreach (var route in Routes) using (await Get(route, 401, 0, "none")) { }
        foreach (var route in new[] { ApiFixture.Root(), ApiFixture.Course() + "/units", ApiFixture.Unit() + "/lessons", ApiFixture.Lesson() + "/activities" })
        foreach (var query in new[] { "pageSize=0", "pageSize=101", "after=bad", "after=0:-1", "locale=%21", "locale=v" })
            using (await Get(route + "?" + query, 400, 0)) { }
        foreach (var route in Routes.Skip(1)) using (await Get(route + "?locale=en_US", 400, 0)) { }
        foreach (var route in new[] { "/api/v1/languages/en_US/learning-courses", ApiFixture.Root() + "/bad_code",
            ApiFixture.Course() + "/units/bad_code", ApiFixture.Unit() + "/lessons/bad_code", ApiFixture.Lesson() + "/activities/bad_code" })
            using (await Get(route, 400, 0)) { }
        foreach (var language in new[] { "ja", "de" })
        {
            var courses = await Read<CurriculumPage<LearningCourseSummaryDto>>(await Get(ApiFixture.Root(language) + "?locale=vi&pageSize=1"));
            Check.That(courses.Items.Count == 1 && courses.NextCursor != null && courses.Items[0].Code == "intro" && courses.Items[0].UnitCount == 2,
                "Course discovery is published-only, counts direct published children and supports ties by ID.");
            var next = await Read<CurriculumPage<LearningCourseSummaryDto>>(await Get(ApiFixture.Root(language) + "?locale=vi&pageSize=1&after=" + Uri.EscapeDataString(courses.NextCursor!)));
            Check.That(next.Items.Single().Code == "empty" && next.NextCursor == null, "Course keyset pagination reaches the final course.");
            var course = await Read<LearningCourseDto>(await Get(ApiFixture.Course(language) + "?locale=vi"));
            Check.That(course.Course.Title == "Khóa " + language && course.Description == "Mô tả khóa tiếng Việt." && course.NativeDescription == "Native course description" && course.Course.TranslationVersion == 1,
                "Course detail contains native and current translated text with source revisions.");
            using (var summary = await Get(ApiFixture.Root(language)))
                Check.That(!(await summary.Content.ReadAsStringAsync()).Contains("Native course description"), "Course lists project metadata without long descriptions.");
            var units = await Read<CurriculumPage<LearningUnitSummaryDto>>(await Get(ApiFixture.Course(language) + "/units?locale=vi&pageSize=1"));
            Check.That(units.Items.Count == 1 && units.Items[0].LearningCourseId == course.Course.Id && units.Items[0].LessonCount == 2 && units.NextCursor != null,
                "Units retain their scoped course ID and published lesson count.");
            using (await Get(ApiFixture.Course(language) + "/units?after=" + Uri.EscapeDataString(units.NextCursor!))) { }
            var unit = await Read<LearningUnitDto>(await Get(ApiFixture.Unit(language) + "?locale=vi"));
            Check.That(unit.Description == "Mô tả nhóm bài." && unit.Unit.TranslationLocale == "vi", "Unit detail applies locale consistently.");
            var lessons = await Read<CurriculumPage<LearningLessonSummaryDto>>(await Get(ApiFixture.Unit(language) + "/lessons?locale=vi&pageSize=1"));
            Check.That(lessons.Items[0].LearningUnitId == unit.Unit.Id && lessons.Items[0].ActivityCount == 12 && lessons.NextCursor != null, "Lessons count published activities.");
            using (await Get(ApiFixture.Unit(language) + "/lessons?after=" + Uri.EscapeDataString(lessons.NextCursor!))) { }
            var lesson = await Read<LearningLessonDto>(await Get(ApiFixture.Lesson(language) + "?locale=vi"));
            Check.That(lesson.Objective == "Giới thiệu bản thân." && lesson.Lesson.TranslationVersion == 1, "Lesson exposes its actual learning objective.");
            var activities = new List<LearningLessonActivityDto>(); string? cursor = null;
            do
            {
                var page = await Read<CurriculumPage<LearningLessonActivityDto>>(await Get(ApiFixture.Lesson(language) + "/activities?locale=vi&pageSize=3" +
                    (cursor is null ? "" : "&after=" + Uri.EscapeDataString(cursor)), queries: 2));
                activities.AddRange(page.Items); cursor = page.NextCursor;
            } while (cursor != null);
            Check.That(activities.Count == 12 && activities.Select(row => row.Kind).SequenceEqual(Enum.GetValues<LearningActivityKind>()) &&
                activities.All(row => row.LearningLessonId == lesson.Lesson.Id && row.Source != null), "All 12 typed sources resolve through a bounded batch with deterministic pagination.");
            foreach (var activity in activities)
            {
                var detail = await Read<LearningLessonActivityDto>(await Get(ApiFixture.Activity(activity.Code, language) + "?locale=vi", queries: 2));
                Check.That(detail.Id == activity.Id && detail.Source!.Code == activity.Source!.Code && detail.Bindings == activity.Bindings,
                    "Activity detail returns the same typed bindings and source route codes as its page.");
            }
            var handwriting = activities.Single(row => row.Kind == LearningActivityKind.HandwritingPractice);
            Check.That(handwriting.IsAvailable && handwriting.Source!.TemplateId != null && handwriting.Source.RelatedVersion > 0 && handwriting.Source.TemplateRevision > 0,
                "Handwriting chooses a current published matching-symbol template.");
            foreach (var activity in activities.Where(row => row.MinQuestionCount.HasValue))
                Check.That(activity.AvailableQuestionCount >= activity.MinQuestionCount && activity.IsAvailable && activity.DefaultQuestionCount <= activity.MaxQuestionCount,
                    "Practice readiness includes current question pools and module-specific limits.");
            using (var raw = await Get(ApiFixture.Lesson(language) + "/activities?locale=vi", queries: 2))
            {
                var body = await raw.Content.ReadAsStringAsync();
                Check.That(!body.Contains("correctOptionIndex") && !body.Contains("strokes") && !body.Contains("Native course description") && !body.Contains("SECRET_DRAFT"),
                    "Activity metadata excludes answers, drawings, long source bodies and draft nodes.");
            }
        }
        var fallback = await Read<LearningCourseDto>(await Get(ApiFixture.Course() + "?locale=fr"));
        Check.That(fallback.Course.TranslationLocale == "en" && fallback.Course.IsTranslationFallback, "Missing requested locale falls back to current English.");
        var native = await Read<LearningCourseDto>(await Get(ApiFixture.Root() + "/empty?locale=vi"));
        Check.That(native.Course.TranslationLocale == null && native.Course.Title == native.Course.NativeTitle && native.Description == native.NativeDescription, "Missing all translations preserves native text.");
        using (await Get(ApiFixture.Root(), user: "b")) { }
        using (await Get(ApiFixture.Lesson() + "/activities", queries: 2, user: "b")) { }
        foreach (var path in new[] { ApiFixture.Root() + "/empty/units", ApiFixture.Course() + "/units/empty/lessons", ApiFixture.Unit() + "/lessons/empty/activities" })
            using (await Get(path, queries: 2)) { }
        foreach (var path in new[] { ApiFixture.Root() + "/missing", ApiFixture.Course() + "/units/missing", ApiFixture.Unit() + "/lessons/missing", ApiFixture.Activity("missing") })
            using (await Get(path, 404)) { }
        foreach (var path in new[] { ApiFixture.Root() + "/missing/units", ApiFixture.Root() + "/empty/units/unit/lessons", ApiFixture.Course() + "/units/empty/lessons/lesson/activities" })
            using (await Get(path, 404, 2)) { }
        using (await Get("/api/v1/languages/zz/learning-courses", 404, 2)) { }
    }

    private async Task Publication(IServiceProvider services, ApiFixture fixture)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var course = fixture.Courses["ja"]; var unit = fixture.Units["ja"]; var lesson = fixture.Lessons["ja"];
        foreach (var route in new[] { ApiFixture.Root() + "/draft", ApiFixture.Course() + "/units/draft", ApiFixture.Unit() + "/lessons/draft", ApiFixture.Activity("draft") })
            using (await Get(route, 404)) { }
        await db.LearningCourses.Where(row => row.Id == course.Id).ExecuteUpdateAsync(set => set.SetProperty(row => row.IsPublished, false));
        foreach (var route in Routes.Skip(1)) using (await Get(route, 404, route.EndsWith("/units") || route.EndsWith("/lessons") || route.EndsWith("/activities") ? 2 : 1)) { }
        await db.LearningCourses.Where(row => row.Id == course.Id).ExecuteUpdateAsync(set => set.SetProperty(row => row.IsPublished, true));
        await db.LearningUnits.Where(row => row.Id == unit.Id).ExecuteUpdateAsync(set => set.SetProperty(row => row.IsPublished, false));
        using (await Get(ApiFixture.Lesson(), 404)) { }
        using (await Get(ApiFixture.Lesson() + "/activities", 404, 2)) { }
        await db.LearningUnits.Where(row => row.Id == unit.Id).ExecuteUpdateAsync(set => set.SetProperty(row => row.IsPublished, true));
        await db.LearningLessons.Where(row => row.Id == lesson.Id).ExecuteUpdateAsync(set => set.SetProperty(row => row.IsPublished, false));
        using (await Get(ApiFixture.Activity("step-0"), 404)) { }
        await db.LearningLessons.Where(row => row.Id == lesson.Id).ExecuteUpdateAsync(set => set.SetProperty(row => row.IsPublished, true));
        await db.Languages.Where(row => row.Id == course.LanguageId).ExecuteUpdateAsync(set => set.SetProperty(row => row.IsEnabled, false));
        foreach (var route in Routes) using (await Get(route, 404, route == Routes[0] || route.EndsWith("/units") || route.EndsWith("/lessons") || route.EndsWith("/activities") ? 2 : 1)) { }
        await db.Languages.Where(row => row.Id == course.LanguageId).ExecuteUpdateAsync(set => set.SetProperty(row => row.IsEnabled, true));
    }

    private async Task Translations(IServiceProvider services, ApiFixture fixture)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var now = services.GetRequiredService<TestClock>().GetUtcNow();
        var course = await db.LearningCourses.SingleAsync(row => row.Id == fixture.Courses["ja"].Id);
        course.Update("Changed native", "Changed description", true, 0, now.AddSeconds(1));
        await db.SaveChangesAsync();
        var old = await Read<LearningCourseDto>(await Get(ApiFixture.Course() + "?locale=vi"));
        Check.That(old.Course.Version == 2 && old.Course.TranslationVersion == null && old.Description == "Changed description", "Stale translations are excluded after a source revision change.");
        var english = await db.LearningCourseTranslations.SingleAsync(row => row.LearningCourseId == course.Id && row.Locale == "en");
        english.Update(course, "Current English", "Current description", now.AddSeconds(1));
        await db.SaveChangesAsync();
        var current = await Read<LearningCourseDto>(await Get(ApiFixture.Course() + "?locale=vi"));
        Check.That(current.Course.TranslationLocale == "en" && current.Course.TranslationVersion == 2 && current.Course.IsTranslationFallback, "A stale preferred translation uses a refreshed English version.");
    }

    private async Task Readiness(IServiceProvider services, ApiFixture fixture)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var activities = fixture.Activities["ja"];
        var grammar = activities.Single(row => row.Kind == LearningActivityKind.GrammarPractice);
        var grammarId = grammar.GrammarPointId!.Value;
        await db.GrammarPoints.Where(row => row.Id == grammarId).ExecuteUpdateAsync(set => set.SetProperty(row => row.IsPublished, false));
        var hidden = await Read<LearningLessonActivityDto>(await Get(ApiFixture.Activity(grammar.Code), queries: 2));
        Check.That(hidden.Source == null && !hidden.IsAvailable && hidden.UnavailableReason == LearningActivityUnavailableReason.SourceUnavailable, "A published activity retains its slot while hidden source metadata stays private.");
        await db.GrammarPoints.Where(row => row.Id == grammarId).ExecuteUpdateAsync(set => set.SetProperty(row => row.IsPublished, true));
        var reading = activities.Single(row => row.Kind == LearningActivityKind.ReadingPractice);
        await db.ReadingQuestions.Where(row => row.ReadingPassageId == reading.ReadingPassageId).ExecuteUpdateAsync(set => set.SetProperty(row => row.PassageVersion, 999));
        var stale = await Read<LearningLessonActivityDto>(await Get(ApiFixture.Activity(reading.Code) + "?locale=vi", queries: 2));
        Check.That(!stale.IsAvailable && stale.AvailableQuestionCount == 0 && stale.UnavailableReason == LearningActivityUnavailableReason.InsufficientQuestions, "Reading readiness reuses current source-version eligibility.");
        var passageVersion = await db.ReadingPassages.Where(row => row.Id == reading.ReadingPassageId).Select(row => row.Version).SingleAsync();
        await db.ReadingQuestions.Where(row => row.ReadingPassageId == reading.ReadingPassageId).ExecuteUpdateAsync(set => set.SetProperty(row => row.PassageVersion, passageVersion));
        var handwriting = activities.Single(row => row.Kind == LearningActivityKind.HandwritingPractice);
        await db.HandwritingTemplates.Where(row => row.WritingSystemItemId == handwriting.WritingSystemItemId).ExecuteUpdateAsync(set => set.SetProperty(row => row.IsPublished, false));
        var missing = await Read<LearningLessonActivityDto>(await Get(ApiFixture.Activity(handwriting.Code), queries: 2));
        Check.That(!missing.IsAvailable && missing.Source != null && missing.Source.TemplateId == null && missing.UnavailableReason == LearningActivityUnavailableReason.MissingTemplate, "Handwriting reports missing current templates without loading drawings.");
        var listen = activities.Single(row => row.Kind == LearningActivityKind.ListeningPractice);
        var entries = await db.LearningTopicItems.Where(row => row.LearningTopicId == listen.LearningTopicId).Select(row => row.VocabularyEntryId).ToArrayAsync();
        await db.VocabularyEntries.Where(row => entries.Contains(row.Id)).ExecuteUpdateAsync(set => set.SetProperty(row => row.AudioUrl, (string?)null));
        var noAudio = await Read<LearningLessonActivityDto>(await Get(ApiFixture.Activity(listen.Code), queries: 2));
        Check.That(!noAudio.IsAvailable && noAudio.AvailableQuestionCount == 0, "Listening readiness follows the actual audio-backed unambiguous question pool.");
    }

    private async Task Snapshot(IServiceProvider services, ApiFixture fixture, string database)
    {
        var target = fixture.Activities["ja"].Single(row => row.Kind == LearningActivityKind.GrammarStudy);
        var hook = services.GetRequiredService<SourceChangeHook>();
        hook.AfterPage = async () =>
        {
            await using var writer = ModelChecks.Context(database);
            await writer.GrammarPoints.Where(row => row.Id == target.GrammarPointId)
                .ExecuteUpdateAsync(set => set.SetProperty(row => row.IsPublished, false).SetProperty(row => row.Version, row => row.Version + 1));
        };
        var snapshot = await Read<LearningLessonActivityDto>(await Get(ApiFixture.Activity(target.Code), queries: 2, changeSource: true));
        var fresh = await Read<LearningLessonActivityDto>(await Get(ApiFixture.Activity(target.Code), queries: 2));
        Check.That(snapshot.IsAvailable && snapshot.Source != null && !fresh.IsAvailable && fresh.Source == null && hook.AfterPage == null,
            "Activity/source queries share a repeatable-read snapshot when another request hides a source between them.");
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var repository = scope.ServiceProvider.GetRequiredService<ICurriculumReadRepository>();
        await repository.GetCoursesAsync("ja", "vi", 20, null, default);
        Check.That(!db.ChangeTracker.Entries().Any() && !db.Database.HasPendingModelChanges(), "Read repositories leave no tracked state or migration changes.");
    }

    private async Task WritingPool(IServiceProvider services, ApiFixture fixture)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var now = services.GetRequiredService<TestClock>().GetUtcNow();
        var system = WritingSystem.Create(9300000, fixture.Courses["ja"].LanguageId, "pool-example", "Pool example", true, 0, now);
        var a = WritingSystemItem.Create(9300001, system.Id, "a", "A", 0, null, null, now);
        var b = WritingSystemItem.Create(9300002, system.Id, "b", "B", 1, null, null, now);
        db.WritingSystems.Add(system); db.WritingSystemItems.AddRange(a, b);
        db.WritingSystemItemReadings.AddRange(
            WritingSystemItemReading.Create(9300003, a.Id, "x", "x", "test", null, 0, now),
            WritingSystemItemReading.Create(9300004, a.Id, "y", "y", "test", null, 1, now),
            WritingSystemItemReading.Create(9300005, b.Id, "y", "y", "test", null, 0, now),
            WritingSystemItemReading.Create(9300006, b.Id, "upper-y", "Y", "test", null, 1, now),
            WritingSystemItemReading.Create(9300007, a.Id, "z", "z", "alternate", null, 2, now),
            WritingSystemItemReading.Create(9300008, b.Id, "z", "z", "alternate", null, 2, now));
        db.LearningLessonActivities.Add(LearningLessonActivity.Create(9300010, fixture.Lessons["ja"], "pool-example",
            LearningActivitySource.ForWritingSystem(system, LearningActivityKind.WritingSystemPractice), true, 50, now));
        await db.SaveChangesAsync();
        var activity = await Read<LearningLessonActivityDto>(await Get(ApiFixture.Activity("pool-example"), queries: 2));
        Check.That(activity.IsAvailable && activity.AvailableQuestionCount == 1, "Writing readiness uses the best single transcription group, distinct targets and all valid aliases.");
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/learning-profiles/7001/writing-systems/pool-example/practice-sessions");
        request.Headers.Authorization = new("Bearer", "curriculum-test-a"); request.Content = JsonContent.Create(new { questionCount = 1 });
        using var response = await client.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();
        Check.That((int)response.StatusCode == 201 && body.Contains(b.Id.ToString()), "The existing writing practice entry point can issue the exact advertised eligible target.");
        db.WritingSystemItemReadings.Add(WritingSystemItemReading.Create(9300009, b.Id, "x", "x", "test", null, 3, now));
        await db.SaveChangesAsync();
        var impossible = await Read<LearningLessonActivityDto>(await Get(ApiFixture.Activity("pool-example"), queries: 2));
        Check.That(!impossible.IsAvailable && impossible.AvailableQuestionCount == 0, "A pool where every target accepts every option is unavailable.");
    }

    private async Task MaximumPage(IServiceProvider services, ApiFixture fixture)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var now = services.GetRequiredService<TestClock>().GetUtcNow();
        var id = fixture.Activities["ja"].Single(row => row.Kind == LearningActivityKind.ReadingStudy).ReadingPassageId;
        var source = await db.ReadingPassages.AsNoTracking().SingleAsync(row => row.Id == id);
        for (var index = 0; index < 100; index++)
            db.LearningLessonActivities.Add(LearningLessonActivity.Create(9400000 + index, fixture.Lessons["ja"], "bulk-" + index,
                LearningActivitySource.ForReading(source, LearningActivityKind.ReadingStudy), true, 100, now));
        await db.SaveChangesAsync();
        var page = await Read<CurriculumPage<LearningLessonActivityDto>>(await Get(ApiFixture.Lesson() + "/activities?pageSize=100&locale=vi", queries: 2));
        Check.That(page.Items.Count == 100 && page.NextCursor != null && page.Items.Select(row => row.Id).Distinct().Count() == 100,
            "The maximum activity page keeps the two-query budget and source batch bounded.");
        var next = await Read<CurriculumPage<LearningLessonActivityDto>>(await Get(ApiFixture.Lesson() + "/activities?pageSize=100&locale=vi&after=" + Uri.EscapeDataString(page.NextCursor!), queries: 2));
        Check.That(next.Items.Count == 13 && next.NextCursor == null && !page.Items.Select(row => row.Id).Intersect(next.Items.Select(row => row.Id)).Any(),
            "A maximum-sized page continues without duplicate or missing activities.");
    }

    private static async Task<string> Fingerprint(string database)
    {
        await using var connection = new NpgsqlConnection(database); await connection.OpenAsync();
        var tables = new List<string>();
        await using (var command = new NpgsqlCommand("SELECT tablename FROM pg_tables WHERE schemaname='public' ORDER BY tablename", connection))
        await using (var reader = await command.ExecuteReaderAsync())
            while (await reader.ReadAsync()) tables.Add(reader.GetString(0));
        var hashes = new List<string>(); using var identifiers = new NpgsqlCommandBuilder();
        foreach (var table in tables)
        {
            await using var command = new NpgsqlCommand($"SELECT md5(COALESCE(jsonb_agg(to_jsonb(t) ORDER BY to_jsonb(t)::text)::text,'')) FROM {identifiers.QuoteIdentifier(table)} AS t", connection);
            hashes.Add((string)(await command.ExecuteScalarAsync())!);
        }
        return string.Join('|', hashes);
    }
}
