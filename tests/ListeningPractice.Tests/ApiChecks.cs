using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Application.LearningProgress.Models;
using Application.ListeningPractice.Models;
using Domain.Languages;
using Domain.LearningProfiles;
using Domain.ListeningPractice;
using Domain.Users;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ListeningPractice.Tests;

internal static class ApiChecks
{
    private const string Root = "/api/v1/learning-profiles/7001/listening-practice";
    private const string Sessions = Root + "/sessions";
    private const string Progress = "/api/v1/learning-profiles/7001/listening-topic-progress";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    { Converters = { new JsonStringEnumConverter() } };

    public static async Task RunAsync(string database)
    {
        await using var app = TestApiHost.Build(database);
        var counter = app.Services.GetRequiredService<SqlCommandCounter>();
        await using (var scope = app.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var now = app.Services.GetRequiredService<TestClock>().GetUtcNow();
            db.Users.AddRange(User.Create(7000, "a@topic-practice.invalid", "A", "Test", null, now),
                User.Create(8000, "b@topic-practice.invalid", "B", "Test", null, now));
            db.Languages.Add(Language.Create(7600, "fr", "Français", true, 99, now));
            db.LearningProfiles.AddRange(
                LearningProfile.Create(7001, 7000, "ja", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, now),
                LearningProfile.Create(7002, 7000, "de", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Work, null, now),
                LearningProfile.Create(7003, 7000, "fr", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Travel, null, now),
                LearningProfile.Create(8001, 8000, "ja", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, now));
            await db.SaveChangesAsync();
        }
        await app.StartAsync();
        using var client = TestApiHost.Client(app);
        async Task<HttpResponseMessage> Send(string method, string path, object? body = null, int status = 200,
            string user = "a", int? queries = null)
        {
            using var request = new HttpRequestMessage(new HttpMethod(method), path);
            if (user != "none") request.Headers.Authorization = new("Bearer", "listening-practice-test-" + user);
            var key = Guid.NewGuid().ToString("N");
            request.Headers.Add("X-Test-Query", key);
            if (body is string raw) request.Content = new StringContent(raw, Encoding.UTF8, "application/json");
            else if (body is not null) request.Content = JsonContent.Create(body);
            var response = await client.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();
            Check.That((int)response.StatusCode == status, $"{method} {path}: expected {status}, got {(int)response.StatusCode}: {content}");
            if (response.IsSuccessStatusCode)
                Check.That(response.Headers.CacheControl?.NoStore == true, "Private listening responses use no-store.");
            if (method == "POST" && path.EndsWith("/sessions") && status == 201)
            {
                using var document = JsonDocument.Parse(content);
                var id = document.RootElement.GetProperty("session").GetProperty("id").GetString();
                Check.That(response.Headers.Location?.AbsolutePath == path + "/" + id,
                    "Created Location points to the profile-scoped detail with the shared /api/v1 prefix.");
            }
            if (queries.HasValue) Check.That(counter.Count(key) == queries, $"SQL budget: expected {queries}, got {counter.Count(key)}.\n{counter.Sql(key)}");
            return response;
        }
        static async Task<T> Read<T>(HttpResponseMessage response)
        { using (response) return (await response.Content.ReadFromJsonAsync<T>(Json))!; }
        async Task<ListeningPracticeSessionDto> Create(string code = "numbers", int count = 5, string path = Sessions, Guid? requestId = null) =>
            await Read<ListeningPracticeSessionDto>(await Send("POST", path,
                new { requestId = requestId ?? Guid.NewGuid(), topicCode = code, questionCount = count }, 201, queries: 6));
        async Task<ListeningPracticeSessionDto> Answer(ListeningPracticeSessionDto session, ListeningPracticeQuestionDto item, int? selected = null)
        {
            int correct;
            await using (var scope = app.Services.CreateAsyncScope())
                correct = await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().ListeningPracticeSessionItems
                    .Where(row => row.Id == long.Parse(item.Id)).Select(row => row.CorrectOptionIndex).SingleAsync();
            return await Read<ListeningPracticeSessionDto>(await Send("POST", AnswerPath(session, item.Id),
                new { selectedOptionIndex = selected ?? correct, version = session.Session.Version }, queries: session.Session.UnansweredCount == 1 ? 5 : 3));
        }
        async Task<ListeningPracticeSessionDto> Complete(ListeningPracticeSessionDto session)
        {
            foreach (var item in session.Items.Where(item => item.AnsweredAt == null)) session = await Answer(session, item);
            return session;
        }
        foreach (var (method, path, body) in new (string, string, object?)[]
        {
            ("GET", Root + "/options", null), ("POST", Sessions, new { requestId = Guid.NewGuid(), topicCode = "numbers" }),
            ("GET", Sessions, null), ("GET", Sessions + "/1", null),
            ("POST", Sessions + "/1/items/1/answer", new { selectedOptionIndex = 0, version = 1 }),
            ("POST", Sessions + "/1/abandon", new { version = 1 }), ("GET", Progress, null),
            ("GET", Progress + "/summary", null), ("GET", Progress + "/1", null)
        }) using (await Send(method, path, body, 401, "none", 0)) { }
        foreach (var body in new[] { "{}", "{\"topicCode\":\"numbers\"}", "{\"requestId\":null,\"topicCode\":\"numbers\"}",
            "{\"requestId\":\"00000000-0000-0000-0000-000000000000\",\"topicCode\":\"numbers\"}",
            "{\"requestId\":\"bad\",\"topicCode\":\"numbers\"}",
            "{\"requestId\":\"11111111-1111-1111-1111-111111111111\",\"topicCode\":\"!\"}",
            "{\"requestId\":\"11111111-1111-1111-1111-111111111111\",\"topicCode\":\"numbers\",\"questionCount\":4}",
            "{\"requestId\":\"11111111-1111-1111-1111-111111111111\",\"topicCode\":\"numbers\",\"userId\":7000}" })
            using (await Send("POST", Sessions, body, 400, queries: 0)) { }
        foreach (var query in new[] { "pageSize=0", "pageSize=101", "before=-1", "before=9223372036854775808", "status=99", "topicCode=%21" })
            using (await Send("GET", Sessions + "?" + query, status: 400, queries: 0)) { }
        foreach (var query in new[] { "pageSize=0", "pageSize=101", "after=bad" })
            using (await Send("GET", Progress + "?" + query, status: 400, queries: 0)) { }
        // Simulate an application DB which has migrated but has not run the audio initializer.
        await using (var scope = app.Services.CreateAsyncScope())
            await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().VocabularyEntries.ExecuteUpdateAsync(set => set.SetProperty(row => row.AudioUrl, (string?)null));
        var notReady = await Read<ListeningPracticeOptionsDto>(await Send("GET", Root + "/options", queries: 1));
        Check.That(notReady.Topics.Count == 7 && notReady.Topics.All(topic => topic.AvailableQuestionCount == 0 && !topic.CanStart), "No audio means no available questions; migration alone never invents audio.");
        using (await Send("POST", Sessions, new { requestId = Guid.NewGuid(), topicCode = "numbers", questionCount = 5 }, 400, queries: 3)) { }
        var unavailableProgress = await Read<ListeningTopicProgressPage>(await Send("GET", Progress, queries: 1));
        Check.That(unavailableProgress.Items.All(topic => !topic.IsAvailable && topic.AvailableQuestionCount == 0 && topic.Version == 0), "Progress readiness matches options when audio is missing.");
        await using (var scope = app.Services.CreateAsyncScope())
            await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().VocabularyEntries.ExecuteUpdateAsync(set => set.SetProperty(row => row.AudioUrl, row => "https://audio.test.invalid/" + row.Id + ".mp3"));
        var options = await Read<ListeningPracticeOptionsDto>(await Send("GET", Root + "/options", queries: 1));
        Check.That(options.LanguageCode == "ja" && options.Topics.Count == 7 && options.Topics.All(row => row.TranslationLocale == "vi" && row.AvailableQuestionCount >= 5), "Options use owned profile language/locale and all seeded topics.");
        var untouched = await Read<ListeningTopicProgressSummaryDto>(await Send("GET", Progress + "/summary", queries: 1));
        Check.That(untouched.TotalTopicCount == 7 && untouched.PracticedTopicCount == 0 && untouched.CompletedSessionCount == 0 && untouched.AccuracyPercentage is null, "GET returns virtual zeros without claiming mastery.");
        var empty = await Read<ListeningTopicProgressPage>(await Send("GET", Progress, queries: 1));
        Check.That(empty.Items.Count == 7 && empty.Items.All(row => row.Version == 0 && row.CreatedAt == null), "Reading unstarted topics creates no progress rows.");
        var emptyOptions = await Read<ListeningPracticeOptionsDto>(await Send("GET", (Root + "/options").Replace("7001", "7003"), queries: 1));
        Check.That(emptyOptions.Topics.Count == 0, "Enabled language with no content returns empty options.");
        using (await Send("GET", Root + "/options", status: 404, user: "b", queries: 1)) { }
        using (await Send("GET", Progress, status: 404, user: "b", queries: 2)) { }
        using (await Send("GET", Progress + "/summary", status: 404, user: "b", queries: 1)) { }
        using (await Send("POST", Sessions, new { requestId = Guid.NewGuid(), topicCode = "numbers" }, 404, "b", 2)) { }
        using (await Send("POST", Sessions, new { requestId = Guid.NewGuid(), topicCode = "missing" }, 404, queries: 2)) { }
        var requestId = Guid.NewGuid();
        var session = await Create(" NUMBERS ", requestId: requestId);
        AssertHidden(session);
        Check.That(session.Session.Version == 1 && session.Session.RequestId == requestId && session.Items.Count == 5 &&
            session.Items.Select(item => item.LearningTopicItemId).Distinct().Count() == 5, "New session snapshots distinct questions.");
        var retry = await Read<ListeningPracticeSessionDto>(await Send("POST", Sessions,
            new { requestId, topicCode = "numbers", questionCount = 5 }, 201, queries: 1));
        Check.That(JsonSerializer.Serialize(retry, Json) == JsonSerializer.Serialize(session, Json), "Create retry returns identical snapshot/order/IDs.");
        foreach (var payload in new[] { new { requestId, topicCode = "calendar", questionCount = 5 }, new { requestId, topicCode = "numbers", questionCount = 6 } })
            using (await Send("POST", Sessions, payload, 409, queries: 1)) { }
        using (await Send("GET", SessionPath(session), status: 404, user: "b", queries: 1)) { }
        using (await Send("GET", SessionPath(session).Replace("7001", "7002"), status: 404, queries: 1)) { }
        using (await Send("GET", Progress + "/" + session.Session.LearningTopicId, status: 404, user: "b", queries: 1)) { }
        foreach (var body in new[] { "{}", "{\"selectedOptionIndex\":0}", "{\"version\":1}", "{\"selectedOptionIndex\":4,\"version\":1}", "{\"selectedOptionIndex\":0,\"version\":0}", "{\"selectedOptionIndex\":0,\"version\":1,\"isCorrect\":true}" })
            using (await Send("POST", AnswerPath(session, session.Items[0].Id), body, 400, queries: 0)) { }
        session = await Answer(session, session.Items[0], 0);
        Check.That(session.Session.Version == 2 && session.Items[0].Term is not null && session.Items[0].Reading is not null &&
            session.Items.Skip(1).All(item => item.CorrectOptionIndex == null && item.Reading == null && item.DisplayText == null && item.Term == null), "Feedback reveals only the answered question.");
        using (await Send("POST", AnswerPath(session, session.Items[0].Id), new { selectedOptionIndex = 0, version = 1 }, 409, queries: 1)) { }
        var unchanged = await Read<ListeningPracticeSessionDto>(await Send("POST", AnswerPath(session, session.Items[0].Id), new { selectedOptionIndex = 0, version = 2 }, queries: 2));
        Check.That(unchanged.Session.Version == 2, "Identical answer with latest version is a no-op.");
        using (await Send("POST", AnswerPath(session, session.Items[0].Id), new { selectedOptionIndex = 1, version = 2 }, 409, queries: 1)) { }
        session = await Complete(session);
        Check.That(session.Session.Status == ListeningPracticeSessionStatus.Completed && session.Session.Version == 7 && session.Session.ProgressRecordedAt != null, "Final answer and progress receipt commit together; completion increments version twice.");
        var progress = await Read<ListeningTopicProgressDto>(await Send("GET", Progress + "/" + session.Session.LearningTopicId, queries: 1));
        Check.That(progress.CompletedSessionCount == 1 && progress.AnsweredQuestionCount == 5 && progress.CorrectAnswerCount == session.Session.CorrectCount && progress.Version == 2, "Server-derived summary matches completed answers.");
        var finalItem = session.Items[^1];
        using (await Send("POST", AnswerPath(session, finalItem.Id), new { selectedOptionIndex = finalItem.SelectedOptionIndex, version = session.Session.Version }, queries: 2)) { }
        progress = await Read<ListeningTopicProgressDto>(await Send("GET", Progress + "/" + session.Session.LearningTopicId, queries: 1));
        Check.That(progress.CompletedSessionCount == 1, "Answer retry never double-counts progress.");
        var abandoned = await Create();
        abandoned = await Answer(abandoned, abandoned.Items[0]);
        abandoned = await Read<ListeningPracticeSessionDto>(await Send("POST", SessionPath(abandoned) + "/abandon", new { version = 2 }, queries: 2));
        using (await Send("POST", SessionPath(abandoned) + "/abandon", new { version = 3 }, queries: 2)) { }
        using (await Send("POST", SessionPath(abandoned) + "/abandon", new { version = 2 }, 409, queries: 1)) { }
        using (await Send("POST", AnswerPath(abandoned, abandoned.Items[1].Id), new { selectedOptionIndex = 0, version = 3 }, 409, queries: 1)) { }
        using (await Send("POST", SessionPath(session) + "/abandon", new { version = session.Session.Version }, 409, queries: 1)) { }
        var summary = await Read<ListeningTopicProgressSummaryDto>(await Send("GET", Progress + "/summary", queries: 1));
        Check.That(summary.CompletedSessionCount == 1 && summary.PracticedTopicCount == 1 && summary.AnsweredQuestionCount == 5, "Abandoned/partial answers do not contribute to progress.");
        var history = await Read<ListeningPracticeSessionPage>(await Send("GET", Sessions + "?status=Completed&topicCode=numbers", queries: 1));
        Check.That(history.Items.Count == 1 && history.Items[0].Id == session.Session.Id, "History filters by topic and status.");
        var page1 = await Read<ListeningTopicProgressPage>(await Send("GET", Progress + "?pageSize=2", queries: 1));
        var page2 = await Read<ListeningTopicProgressPage>(await Send("GET", Progress + "?pageSize=2&after=" + page1.NextCursor, queries: 1));
        Check.That(page1.NextCursor != null && !page1.Items.Select(row => row.LearningTopicId).Intersect(page2.Items.Select(row => row.LearningTopicId)).Any(), "Progress keyset pages are disjoint.");
        // Exercise every seeded topic in both languages, including aliases and variable-size choice sets.
        foreach (var languageProfile in new[] { "7001", "7002" })
        {
            var languageOptions = await Read<ListeningPracticeOptionsDto>(await Send("GET", (Root + "/options").Replace("7001", languageProfile), queries: 1));
            foreach (var topic in languageOptions.Topics)
            {
                var issued = await Create(topic.Code, 10, Sessions.Replace("7001", languageProfile));
                AssertHidden(issued);
                Check.That(issued.Items.All(item => item.Options.Count is >= 2 and <= 4 && item.Options.Distinct(StringComparer.OrdinalIgnoreCase).Count() == item.Options.Count), "Choices are distinct and bounded across all seeded topics/languages.");
            }
        }
        await ConcurrencyChecks(app.Services, client, Create, Answer);
        await RepositoryChecks.RunAsync(app.Services);
        await EligibilityChecks.RunAsync(app.Services, client);
        // History/progress and create retries remain available after catalog publication and language changes.
        var preserved = await Create("calendar");
        await using (var scope = app.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var topicId = long.Parse(preserved.Session.LearningTopicId);
            var wordIds = preserved.Items.Select(item => long.Parse(item.VocabularyEntryId)).ToArray();
            await db.VocabularyEntries.Where(row => wordIds.Contains(row.Id)).ExecuteUpdateAsync(set => set
                .SetProperty(row => row.AudioUrl, (string?)null).SetProperty(row => row.Reading, "edited-live-reading")
                .SetProperty(row => row.Version, row => row.Version + 1));
            await db.LearningTopics.Where(row => row.Id == topicId).ExecuteUpdateAsync(set => set.SetProperty(row => row.IsPublished, false).SetProperty(row => row.Version, row => row.Version + 1));
            await db.Languages.Where(row => row.Code == "ja").ExecuteUpdateAsync(set => set.SetProperty(row => row.IsEnabled, false));
        }
        var issuedAudio = preserved.Items.Select(item => item.AudioUrl).ToArray();
        preserved = await Complete(preserved);
        Check.That(preserved.Items.Select(item => item.AudioUrl).SequenceEqual(issuedAudio) && preserved.Items.All(item => item.Reading != "edited-live-reading"),
            "Live audio removal/text edits do not mutate issued audio or feedback snapshots.");
        using (await Send("GET", Root + "/options", status: 404, queries: 1)) { }
        using (await Send("POST", Sessions, new { requestId = Guid.NewGuid(), topicCode = "numbers" }, 404, queries: 2)) { }
        retry = await Read<ListeningPracticeSessionDto>(await Send("POST", Sessions,
            new { requestId = preserved.Session.RequestId, topicCode = "calendar", questionCount = 5 }, 201, queries: 1));
        Check.That(retry.Session.Id == preserved.Session.Id && retry.Session.Status == ListeningPracticeSessionStatus.Completed, "Create retry does not require live published catalog.");
        progress = await Read<ListeningTopicProgressDto>(await Send("GET", Progress + "/" + preserved.Session.LearningTopicId, queries: 1));
        Check.That(!progress.IsAvailable && progress.CompletedSessionCount == 1, "Historical progress survives hidden content and disabled language.");
        using (await Send("GET", SessionPath(preserved), queries: 1)) { }
        await using (var scope = app.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            Check.That(!await db.VocabularyLearningProgress.AnyAsync() && !await db.GrammarPointProgress.AnyAsync() && !await db.LearningTopicProgress.AnyAsync() && !db.Database.HasPendingModelChanges(), "Feature changes neither other progress modules nor schema.");
        }
        await app.StopAsync();
        await using var limited = TestApiHost.Build(database, 1);
        await limited.StartAsync();
        using var limitedClient = TestApiHost.Client(limited);
        limitedClient.DefaultRequestHeaders.Authorization = new("Bearer", "listening-practice-test-a");
        using var accepted = await limitedClient.GetAsync(Progress + "/summary");
        using var blocked = await limitedClient.GetAsync(Sessions);
        Check.That(accepted.IsSuccessStatusCode && (int)blocked.StatusCode == 429 && blocked.Headers.RetryAfter != null, "Shared profile rate limiter applies to both APIs.");
        await limited.StopAsync();
    }

    private static async Task ConcurrencyChecks(IServiceProvider services, HttpClient client,
        Func<string, int, string, Guid?, Task<ListeningPracticeSessionDto>> create,
        Func<ListeningPracticeSessionDto, ListeningPracticeQuestionDto, int?, Task<ListeningPracticeSessionDto>> answer)
    {
        async Task<(int Status, ListeningPracticeSessionDto? Session)> Post(string path, object body)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, path);
            request.Headers.Authorization = new("Bearer", "listening-practice-test-a");
            request.Content = JsonContent.Create(body);
            using var response = await client.SendAsync(request);
            return ((int)response.StatusCode, response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<ListeningPracticeSessionDto>(Json) : null);
        }
        var requestId = Guid.NewGuid();
        var issued = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => Post(Sessions, new { requestId, topicCode = "numbers", questionCount = 5 })));
        Check.That(issued.All(row => row.Status == 201) && issued.Select(row => row.Session!.Session.Id).Distinct().Count() == 1, "Concurrent request retries issue exactly one snapshot.");
        var race = issued[0].Session!;
        var writers = await Task.WhenAll(race.Items.Take(2).Select(item => Post(AnswerPath(race, item.Id), new { selectedOptionIndex = 0, version = 1 })));
        Check.That(writers.Select(row => row.Status).Order().SequenceEqual(new[] { 200, 409 }), "Different answers with the same version have exactly one winner.");
        var a = await create("money-and-prices", 5, Sessions, null);
        var b = await create("money-and-prices", 5, Sessions, null);
        foreach (var item in a.Items.Take(4)) a = await answer(a, item, null);
        foreach (var item in b.Items.Take(4)) b = await answer(b, item, null);
        var completions = await Task.WhenAll(new[] { a, b }.Select(session => Post(AnswerPath(session, session.Items[^1].Id), new { selectedOptionIndex = 0, version = session.Session.Version })));
        Check.That(completions.All(row => row.Status == 200), "Concurrent different-session completions both succeed.");
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var topicId = long.Parse(a.Session.LearningTopicId);
        var progress = await db.ListeningTopicProgress.SingleAsync(row => row.LearningProfileId == 7001 && row.LearningTopicId == topicId);
        Check.That(progress.CompletedSessionCount == 2 && progress.AnsweredQuestionCount == 10 && progress.Version == 3,
            "Summary row locking preserves both increments and both completion receipts.");
        // An answer/abandon race must not leave a child answer after an abandon winner.
        var terminal = await create("age", 5, Sessions, null);
        foreach (var item in terminal.Items.Take(4)) terminal = await answer(terminal, item, null);
        var terminalWriters = await Task.WhenAll(Post(AnswerPath(terminal, terminal.Items[^1].Id), new { selectedOptionIndex = 0, version = terminal.Session.Version }),
            Post(SessionPath(terminal) + "/abandon", new { version = terminal.Session.Version }));
        Check.That(terminalWriters.Select(row => row.Status).Order().SequenceEqual(new[] { 200, 409 }), "Completion and abandon race has exactly one winner.");
    }

    private static string SessionPath(ListeningPracticeSessionDto session) => Sessions.Replace("7001", session.Session.LearningProfileId) + "/" + session.Session.Id;
    private static string AnswerPath(ListeningPracticeSessionDto session, string itemId) => SessionPath(session) + "/items/" + itemId + "/answer";
    private static void AssertHidden(ListeningPracticeSessionDto session) => Check.That(session.Items.All(item =>
        item.CorrectOptionIndex == null && item.Reading == null && item.DisplayText == null && item.Term == null && item.IsCorrect == null && item.AudioUrl.StartsWith("https://")), "Pending answers and source readings stay hidden.");
}
