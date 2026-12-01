using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Application.LearningProgress.Models;
using Domain.LearningProfiles;
using Domain.Users;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GrammarProgress.Tests;

internal static class ApiChecks
{
    private const string Root = "/api/v1/learning-profiles/21001";
    private const string SummaryPath = Root + "/grammar-progress";
    private const string PagePath = Root + "/grammar-points/progress";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public static async Task RunAsync(string database)
    {
        await using var app = TestApiHost.Build(database);
        var clock = app.Services.GetRequiredService<TestClock>();
        var counter = app.Services.GetRequiredService<SqlCommandCounter>();
        long[] points;
        long germanPoint;
        await using (var scope = app.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var now = clock.GetUtcNow();
            db.Users.AddRange(User.Create(21000, "a@grammar-progress-api.invalid", "A", "Test", null, now),
                User.Create(22000, "b@grammar-progress-api.invalid", "B", "Test", null, now));
            db.LearningProfiles.AddRange(
                LearningProfile.Create(21001, 21000, "ja", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, now),
                LearningProfile.Create(21002, 21000, "de", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Work, null, now),
                LearningProfile.Create(21003, 21000, "fr", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Travel, null, now),
                LearningProfile.Create(22001, 22000, "ja", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, now));
            await db.SaveChangesAsync();
            points = await db.GrammarPoints.Where(point => db.Languages.Any(language => language.Id == point.LanguageId && language.Code == "ja"))
                .OrderBy(point => point.SortOrder).ThenBy(point => point.Id).Select(point => point.Id).ToArrayAsync();
            germanPoint = await db.GrammarPoints.Where(point => db.Languages.Any(language => language.Id == point.LanguageId && language.Code == "de"))
                .OrderBy(point => point.SortOrder).ThenBy(point => point.Id).Select(point => point.Id).FirstAsync();
        }
        await app.StartAsync();
        using var client = TestApiHost.Client(app);
        async Task<HttpResponseMessage> Send(string method, string path, object? body = null, int status = 200,
            string user = "a", int? queries = null, bool? writes = null)
        {
            using var request = new HttpRequestMessage(new HttpMethod(method), path);
            if (user != "none") request.Headers.Authorization = new("Bearer", "grammar-progress-test-" + user);
            var key = Guid.NewGuid().ToString("N");
            request.Headers.Add("X-Test-Query", key);
            if (body is string raw) request.Content = new StringContent(raw, Encoding.UTF8, "application/json");
            else if (body is not null) request.Content = JsonContent.Create(body);
            var response = await client.SendAsync(request);
            if ((int)response.StatusCode != status)
                throw new InvalidOperationException($"{method} {path}: expected {status}, got {(int)response.StatusCode}: {await response.Content.ReadAsStringAsync()}");
            Check.That(true, $"HTTP status for {method} {path}.");
            if (queries.HasValue) Check.That(counter.Count(key) == queries, $"SQL budget expected {queries}, got {counter.Count(key)} for {method} {path}.\n{counter.Sql(key)}");
            if (writes.HasValue)
            {
                var sql = counter.Sql(key);
                var hasWrite = sql.Contains("INSERT INTO", StringComparison.Ordinal) || sql.Contains("UPDATE grammar_point_progress", StringComparison.Ordinal);
                Check.That(hasWrite == writes.Value, "Only mutations issue write statements.");
            }
            if (response.IsSuccessStatusCode) Check.That(response.Headers.CacheControl?.NoStore == true, "Private responses are no-store.");
            return response;
        }
        static async Task<T> Read<T>(HttpResponseMessage response)
        {
            using (response) return (await response.Content.ReadFromJsonAsync<T>(Json))!;
        }
        async Task<GrammarPointProgressDto> Record(long id, string action, long version, string path = Root, bool writes = true) =>
            await Read<GrammarPointProgressDto>(await Send("POST", PointPath(id, path), new { action, version }, queries: 2, writes: writes));
        async Task<GrammarPointProgressPage> Page(string suffix = "", int queries = 1) =>
            await Read<GrammarPointProgressPage>(await Send("GET", PagePath + suffix, queries: queries, writes: false));

        foreach (var path in new[] { SummaryPath, PagePath, PointPath(points[0]) })
            using (await Send("GET", path, status: 401, user: "none", queries: 0)) { }
        using (await Send("POST", PointPath(points[0]), new { action = "Study", version = 0 }, 401, "none", 0)) { }
        var summary = await Read<GrammarProgressSummaryDto>(await Send("GET", SummaryPath, queries: 1, writes: false));
        Check.That(summary.TargetLanguage == "ja" && summary.TotalPoints == 50 && summary.NotStartedPoints == 50 &&
            summary.LearningPoints == 0 && summary.CompletedPoints == 0 && summary.CompletionPercentage == 0 && summary.LastStudiedAt is null,
            "Summary counts the whole published catalog, including points without exercises.");
        var first = await Read<GrammarPointProgressDto>(await Send("GET", PointPath(points[0]), queries: 1, writes: false));
        Check.That(first.Status == GrammarPointLearningState.NotStarted && first.Version == 0 && first.LastStudiedAt is null &&
            first.CreatedAt is null && first.CompletedAt is null && first.UpdatedAt is null && first.GrammarPointId == points[0].ToString(),
            "Unstarted points expose virtual state and a string Snowflake ID.");
        var page = await Page();
        Check.That(page.Items.Count == 50 && page.NextCursor is null && page.Items.All(point => point.Status == GrammarPointLearningState.NotStarted),
            "The full default page includes every unstarted point.");
        var seen = new HashSet<string>();
        string? cursor = null;
        do
        {
            var part = await Page("?pageSize=7" + (cursor is null ? "" : "&after=" + Uri.EscapeDataString(cursor)));
            foreach (var point in part.Items) Check.That(seen.Add(point.GrammarPointId), "Cursor pages have distinct points.");
            cursor = part.NextCursor;
        } while (cursor is not null);
        Check.That(seen.Count == 50, "Catalog cursor covers all fifty grammar points.");
        using (await Send("GET", SummaryPath, status: 404, user: "b", queries: 1)) { }
        using (await Send("GET", PagePath, status: 404, user: "b", queries: 2)) { }
        using (await Send("GET", PointPath(points[0]), status: 404, user: "b", queries: 1)) { }
        using (await Send("POST", PointPath(points[0]), new { action = "Complete", version = 0 }, 404, "b", 1)) { }
        using (await Send("GET", PointPath(germanPoint), status: 404, queries: 1)) { }
        using (await Send("POST", PointPath(germanPoint), new { action = "Study", version = 0 }, 404, queries: 1)) { }
        using (await Send("GET", PointPath(long.MaxValue), status: 404, queries: 1)) { }
        using (await Send("GET", SummaryPath.Replace("21001", "99999"), status: 404, queries: 1)) { }
        var empty = await Read<GrammarProgressSummaryDto>(await Send("GET", SummaryPath.Replace("21001", "21003"), queries: 1));
        Check.That(empty.TargetLanguage == "fr" && empty.TotalPoints == 0 && empty.CompletionPercentage == 0 && empty.LastStudiedAt is null,
            "An owned profile without enabled catalog has a zero summary.");
        var emptyPage = await Read<GrammarPointProgressPage>(await Send("GET", PagePath.Replace("21001", "21003"), queries: 2));
        Check.That(emptyPage.Items.Count == 0 && emptyPage.NextCursor is null, "Its progress collection is empty.");
        foreach (var query in new[] { "pageSize=0", "pageSize=101", "after=bad", "after=-1:2", "after=0:0", "after=0:9223372036854775808", "status=Unknown", "status=99" })
            using (await Send("GET", PagePath + "?" + query, status: 400, queries: 0)) { }
        foreach (var body in new[] { "{}", "{\"action\":\"Study\"}", "{\"version\":0}", "{\"action\":\"Study\",\"version\":-1}",
            "{\"action\":\"Study\",\"version\":null}", "{\"action\":\"Other\",\"version\":0}", "{\"action\":99,\"version\":0}",
            "{\"action\":\"Study\",\"version\":0,\"userId\":22000}", "{\"action\":\"Complete\",\"version\":0,\"completedAt\":\"2026-11-18T12:00:00Z\"}" })
            using (await Send("POST", PointPath(points[0]), body, 400, queries: 0)) { }
        using (await Send("POST", PointPath(points[0]), "{\"padding\":\"" + new string('x', 5000) + "\"}", 413, queries: 0)) { }
        using (await Send("POST", PointPath(points[0]), new { action = "Restart", version = 0 }, 400, queries: 1)) { }
        using (await Send("POST", PointPath(points[0]), new { action = "Study", version = 1 }, 409, queries: 1)) { }
        await using (var scope = app.Services.CreateAsyncScope())
            Check.That(!await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().GrammarPointProgress.AnyAsync(), "Reads and invalid commands create no personal rows.");

        first = await Record(points[0], "Study", 0);
        Check.That(first.Status == GrammarPointLearningState.Learning && first.Version == 1 && first.CreatedAt == clock.GetUtcNow(), "Study starts a point at version one.");
        var repeated = await Record(points[0], "Study", 1, writes: false);
        Check.That(repeated == first, "Study at the same timestamp is a no-op.");
        using (await Send("POST", PointPath(points[0]), new { action = "Study", version = 0 }, 409, queries: 1)) { }
        var otherView = await Read<GrammarPointProgressDto>(await Send("GET", PointPath(points[0], Root.Replace("21001", "22001")), user: "b", queries: 1));
        Check.That(otherView.Status == GrammarPointLearningState.NotStarted, "Users have independent progress on the same point.");
        clock.Advance();
        first = await Record(points[0], "Complete", 1);
        var completion = first.CompletedAt;
        var completedRetry = await Record(points[0], "Complete", 2, writes: false);
        Check.That(completedRetry == first && first.Status == GrammarPointLearningState.Completed, "Repeated completion retains version and time.");
        clock.Advance();
        first = await Record(points[0], "Study", 2);
        Check.That(first.Version == 3 && first.Status == GrammarPointLearningState.Completed && first.CompletedAt == completion, "Reviewing completed content retains completion.");
        clock.Advance();
        first = await Record(points[0], "Restart", 3);
        Check.That(first.Status == GrammarPointLearningState.Learning && first.Version == 4 && first.CompletedAt is null &&
            first.CreatedAt == completedRetry.CreatedAt, "Restart retains the original start and clears completion.");
        var restartRetry = await Record(points[0], "Restart", 4, writes: false);
        Check.That(restartRetry == first, "Restart while Learning is a no-op.");
        var directComplete = await Record(points[1], "Complete", 0);
        Check.That(directComplete.Status == GrammarPointLearningState.Completed && directComplete.Version == 2, "First action can complete a point in one request.");
        summary = await Read<GrammarProgressSummaryDto>(await Send("GET", SummaryPath, queries: 1));
        Check.That(summary.LearningPoints == 1 && summary.CompletedPoints == 1 && summary.NotStartedPoints == 48 &&
            summary.CompletionPercentage == 2m && summary.LastStudiedAt == clock.GetUtcNow(), "Summary derives correct totals and completion percentage.");
        Check.That((await Page("?status=Learning")).Items.Single().GrammarPointId == points[0].ToString(), "Learning filter.");
        Check.That((await Page("?status=Completed")).Items.Single().GrammarPointId == points[1].ToString(), "Completed filter.");
        Check.That((await Page("?status=NotStarted")).Items.Count == 48, "NotStarted filter uses absent rows.");
        var exhausted = await Page("?after=2147483647:9223372036854775807", 2);
        Check.That(exhausted.Items.Count == 0 && exhausted.NextCursor is null, "An exhausted cursor is a valid empty page.");
        var german = await Record(germanPoint, "Complete", 0, Root.Replace("21001", "21002"));
        var germanSummary = await Read<GrammarProgressSummaryDto>(await Send("GET", SummaryPath.Replace("21001", "21002"), queries: 1));
        Check.That(german.GrammarPointId == germanPoint.ToString() && germanSummary.TargetLanguage == "de" && germanSummary.CompletedPoints == 1,
            "German uses the same profile-scoped API flow.");
        var theoretical = await Record(points[^1], "Study", 0);
        Check.That(theoretical.Version == 1, "Theory points can be studied before their practice question set exists.");

        async Task<int> Race(long id, string action, long version)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, PointPath(id));
            request.Headers.Authorization = new("Bearer", "grammar-progress-test-a");
            request.Content = JsonContent.Create(new { action, version });
            using var response = await client.SendAsync(request);
            return (int)response.StatusCode;
        }
        var createRace = await Task.WhenAll(Race(points[3], "Study", 0), Race(points[3], "Study", 0));
        Check.That(createRace.Order().SequenceEqual(new[] { 200, 409 }), "Concurrent creates have one winner.");
        clock.Advance();
        var updateRace = await Task.WhenAll(Race(points[3], "Study", 1), Race(points[3], "Complete", 1));
        Check.That(updateRace.Order().SequenceEqual(new[] { 200, 409 }), "Concurrent updates have one winner.");
        var raced = await Read<GrammarPointProgressDto>(await Send("GET", PointPath(points[3]), queries: 1));
        Check.That(raced.Version == 2, "Only one concurrent update is persisted.");
        await RepositoryChecks.RunAsync(app.Services, database, points[10], points[11]);
        var futureStudy = await Record(points[11], "Study", 1, writes: false);
        Check.That(futureStudy.Version == 1 && futureStudy.LastStudiedAt == clock.GetUtcNow().AddHours(1),
            "A lagging server clock uses the latest persisted event time.");
        await PublicationChecks(app.Services, points[0], germanPoint);
        using (await Send("GET", PointPath(points[0]), status: 404, queries: 1)) { }
        using (await Send("POST", PointPath(points[0]), new { action = "Study", version = first.Version }, 404, queries: 1)) { }
        summary = await Read<GrammarProgressSummaryDto>(await Send("GET", SummaryPath, queries: 1));
        Check.That(summary.TotalPoints == 49, "Unpublished points are excluded from visible progress totals.");
        var disabled = await Read<GrammarProgressSummaryDto>(await Send("GET", SummaryPath.Replace("21001", "21002"), queries: 1));
        Check.That(disabled.TotalPoints == 0 && disabled.CompletedPoints == 0, "Disabled language returns empty visible totals.");
        using (await Send("GET", PointPath(germanPoint, Root.Replace("21001", "21002")), status: 404, queries: 1)) { }
        using (await Send("POST", PointPath(germanPoint, Root.Replace("21001", "21002")), new { action = "Study", version = 2 }, 404, queries: 1)) { }
        await using (var scope = app.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            Check.That(await db.GrammarPointProgress.AnyAsync(progress => progress.LearningProfileId == 21002 && progress.GrammarPointId == germanPoint) &&
                await db.LearningProfiles.Where(profile => profile.Id >= 21001 && profile.Id <= 22001).AllAsync(profile => profile.Version == 1),
                "Visibility changes preserve stored progress and profile versions.");
            Check.That(await db.GrammarPracticeSessions.CountAsync() == 1 && await db.GrammarPracticeSessionItems.CountAsync() == 5 &&
                !db.Database.HasPendingModelChanges(), "Progress writes preserve practice history and use the existing schema.");
        }
        await app.StopAsync();
        await using var limited = TestApiHost.Build(database, 1);
        await limited.StartAsync();
        using var limitedClient = TestApiHost.Client(limited);
        limitedClient.DefaultRequestHeaders.Authorization = new("Bearer", "grammar-progress-test-a");
        using var accepted = await limitedClient.GetAsync(SummaryPath);
        Check.That(accepted.IsSuccessStatusCode, "The shared rate limiter accepts the first request.");
        using var blockedRequest = new HttpRequestMessage(HttpMethod.Get, PagePath);
        blockedRequest.Headers.Add("X-Test-Query", "rate-blocked");
        using var blocked = await limitedClient.SendAsync(blockedRequest);
        Check.That((int)blocked.StatusCode == 429 && blocked.Headers.RetryAfter is not null && blocked.Headers.CacheControl?.NoStore == true &&
            limited.Services.GetRequiredService<SqlCommandCounter>().Count("rate-blocked") == 0, "Rate limit rejection precedes feature SQL.");
        await limited.StopAsync();
    }

    private static string PointPath(long id, string root = Root) => root + "/grammar-points/" + id + "/progress";

    private static async Task PublicationChecks(IServiceProvider services, long pointId, long germanPointId)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var point = await db.GrammarPoints.SingleAsync(point => point.Id == pointId);
        var now = services.GetRequiredService<TestClock>().GetUtcNow();
        point.Update(point.NativeName, point.Pattern, false, point.SortOrder, now);
        var language = await db.Languages.SingleAsync(language => db.GrammarPoints.Any(point => point.Id == germanPointId && point.LanguageId == language.Id));
        language.Update(language.NativeName, false, language.SortOrder, now);
        await db.SaveChangesAsync();
    }
}
