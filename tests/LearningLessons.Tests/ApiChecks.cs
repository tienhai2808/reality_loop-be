using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Application.LearningLessons.Models;
using Application.Today.Models;
using Domain.Curriculum;
using Domain.LearningLessons;
using Domain.LearningProfiles;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LearningLessons.Tests;

internal sealed partial class ApiChecks(HttpClient client, SqlCommandCounter counter)
{
    private const long Profile = 70001;
    private const string Root = "/api/v1/learning-profiles/70001/learning-lessons";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };
    internal static async Task Run(string database)
    {
        await SeedApi(database);
        await using var app = TestApiHost.Build(database);
        await app.StartAsync();
        using var client = TestApiHost.Client(app);
        var check = new ApiChecks(client, app.Services.GetRequiredService<SqlCommandCounter>());
        await check.GuardsAndCatalog(database);
        Console.WriteLine("Checking lesson HTTP read projections.");
        using (await check.Send(HttpMethod.Get, Root + "/next", queries: 1)) { }
        using (await check.Send(HttpMethod.Get, Root + "/progress/summary", queries: 1)) { }
        using (await check.Send(HttpMethod.Get, Root + "/progress", queries: 1)) { }
        using (await check.Send(HttpMethod.Get, Root + "/progress/70022", queries: 1)) { }
        using (await check.Send(HttpMethod.Get, "/api/v1/learning-profiles/70001/today", queries: 3)) { }
        var request = Guid.NewGuid();
        var session = await Read<LearningLessonSessionDto>(await check.Send(HttpMethod.Post, Root + "/sessions",
            new { lessonId = "70022", lessonVersion = 1, requestId = request }, 201, 7));
        Check.That(session.Items.Count == 12 && session.IsContentCurrent && session.Session.Version == 1 && session.NextItemId == session.Items.First().Id,
            "Start creates all twelve activity kinds from the authoritative plan, with string IDs and first activity.");
        using (await check.Send(HttpMethod.Get, Root + "/sessions/" + session.Session.Id, queries: 3)) { }
        var replay = await Read<LearningLessonSessionDto>(await check.Send(HttpMethod.Post, Root + "/sessions",
            new { lessonId = 70022, lessonVersion = 1, requestId = request }, queries: 3));
        Check.That(replay.Session.Id == session.Session.Id, "Exact start replay returns the same persisted session.");
        var changed = await Read<LearningLessonSessionDto>(await check.Send(HttpMethod.Post, Root + $"/sessions/{session.Session.Id}/items/{session.NextItemId}/complete",
            new { version = session.Session.Version }, queries: 5));
        Check.That(changed.Session.CompletedActivityCount == 1 && changed.Session.Version == 2, "Study acknowledgement advances one item and CAS version.");
        var clock=app.Services.GetRequiredService<TestClock>();
        changed=await check.Lifecycle(database,clock,changed);
        await check.Revisions(database,clock,changed);
        await check.Races(database,clock,app.Services);
        await check.PagesAndReadOnly(database,clock);
        await app.StopAsync();
        await RateLimit(database);
    }

    private async Task<HttpResponseMessage> Send(HttpMethod method, string path, object? body = null, int status = 200,
        int? queries = null, string user = "a", bool hook = false)
    {
        using var request = new HttpRequestMessage(method, path);
        if (user != "none") request.Headers.Authorization = new("Bearer", "lesson-test-" + user);
        var key = Guid.NewGuid().ToString("N"); request.Headers.Add("X-Test-Query", key);
        if (hook) request.Headers.Add("X-Test-Delete-Proof","yes");
        if (body is not null) request.Content = JsonContent.Create(body);
        var response = await client.SendAsync(request); var text = await response.Content.ReadAsStringAsync();
        Check.That((int)response.StatusCode == status, $"{method} {path}: expected {status}, got {(int)response.StatusCode}: {text}");
        if (queries.HasValue) Check.That(counter.Count(key) == queries, $"SQL budget {method} {path}: expected {queries}, got {counter.Count(key)}");
        if (response.IsSuccessStatusCode) Check.That(response.Headers.CacheControl?.NoStore == true, "Lesson API responses are no-store.");
        return response;
    }
    private static async Task<T> Read<T>(HttpResponseMessage response)
    { using (response) return (await response.Content.ReadFromJsonAsync<T>(Json))!; }
}
