using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Common.Interfaces;
using Application.LearningProgress.Models;
using Application.ReadingPractice.Models;
using Application.Today.Models;
using Domain.Languages;
using Domain.LearningProfiles;
using Domain.Reading;
using Domain.ReadingPractice;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ReadingPractice.Tests;

internal sealed class ApiChecks(HttpClient client, SqlCommandCounter counter)
{
    private const string Profile = "/api/v1/learning-profiles/7002";
    private const string Root = Profile + "/reading-practice";
    private const string Sessions = Root + "/sessions";
    private const string Progress = Profile + "/reading-passage-progress";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };

    internal static async Task RunAsync(string database)
    {
        await using var app = TestApiHost.Build(database);
        var now = app.Services.GetRequiredService<TestClock>().GetUtcNow();
        await using (var scope = app.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Languages.Add(Language.Create(7600, "es", "Español", true, 99, now));
            db.LearningProfiles.AddRange(
                LearningProfile.Create(7003, 7000, "es", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, now),
                LearningProfile.Create(8002, 8000, "de", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, now));
            await db.SaveChangesAsync();
        }
        await app.StartAsync();
        using var client = TestApiHost.Client(app);
        var checks = new ApiChecks(client, app.Services.GetRequiredService<SqlCommandCounter>());
        await checks.Http(app.Services);
        await RepositoryChecks.RunAsync(app.Services);
        await checks.Eligibility(app.Services);
        await app.StopAsync();
        await using var limited = TestApiHost.Build(database, 1);
        await limited.StartAsync();
        using var rateClient = TestApiHost.Client(limited);
        var rate = new ApiChecks(rateClient, limited.Services.GetRequiredService<SqlCommandCounter>());
        using (await rate.Send("GET", Progress + "/summary")) { }
        using (var response = await rate.Send("GET", Progress + "/summary", status: 429, queries: 0))
            Check.That(response.Headers.RetryAfter is not null, "Rate limiting returns Retry-After before DB access.");
        await limited.StopAsync();
    }

    private async Task<HttpResponseMessage> Send(string method, string path, object? body = null, int status = 200, int? queries = 1, string user = "a")
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), path);
        if (user != "none") request.Headers.Authorization = new("Bearer", "reading-practice-test-" + user);
        var key = Guid.NewGuid().ToString("N"); request.Headers.Add("X-Test-Query", key);
        if (body is string raw) request.Content = new StringContent(raw, Encoding.UTF8, "application/json");
        else if (body is not null) request.Content = JsonContent.Create(body);
        var response = await client.SendAsync(request);
        var content = await response.Content.ReadAsStringAsync();
        Check.That(status == -1 || (int)response.StatusCode == status, $"{method} {path}: expected {status}, got {(int)response.StatusCode}: {content}");
        if (queries.HasValue) Check.That(counter.Count(key) == queries, $"SQL budget: expected {queries}, got {counter.Count(key)}.\n{counter.Sql(key)}");
        if (response.IsSuccessStatusCode) Check.That(response.Headers.CacheControl?.NoStore == true, "Reading practice uses no-store.");
        if (status == 201)
        {
            using var document = JsonDocument.Parse(content);
            var id = document.RootElement.GetProperty("session").GetProperty("id").GetString();
            Check.That(response.Headers.Location?.AbsolutePath == path + "/" + id, "Created Location includes /api/v1 and the profile-scoped session.");
        }
        return response;
    }
    private static async Task<T> Read<T>(HttpResponseMessage response)
    { using (response) return (await response.Content.ReadFromJsonAsync<T>(Json))!; }
    private async Task<ReadingPracticeSessionDto> Start(string code = "introductions-student", int count = 5, Guid? requestId = null, long version = 1,
        string path = Sessions, int? queries = 6) => await Read<ReadingPracticeSessionDto>(await Send("POST", path,
            new { requestId = requestId ?? Guid.NewGuid(), passageCode = code, passageVersion = version, questionCount = count }, 201, queries));
    private async Task<ReadingPracticeSessionDto> Answer(ReadingPracticeSessionDto session, ReadingPracticeQuestionDto item, int index, int? queries = null) =>
        await Read<ReadingPracticeSessionDto>(await Send("POST", Sessions + "/" + session.Session.Id + "/items/" + item.Id + "/answer",
            new { selectedOptionIndex = index, version = session.Session.Version }, queries: queries ?? (session.Session.UnansweredCount == 1 ? 5 : 3)));
    private async Task<ReadingPracticeSessionDto> Complete(IServiceProvider services, ReadingPracticeSessionDto session, int incorrect = 0)
    {
        Dictionary<long, int> answers;
        await using (var scope = services.CreateAsyncScope())
            answers = await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().ReadingPracticeSessionItems.AsNoTracking()
                .Where(row => row.SessionId == long.Parse(session.Session.Id)).ToDictionaryAsync(row => row.Id, row => row.CorrectOptionIndex);
        foreach (var item in session.Items.Where(row => row.AnsweredAt == null))
            session = await Answer(session, item, item.Position < incorrect ? (answers[long.Parse(item.Id)] + 1) % item.Options.Count : answers[long.Parse(item.Id)]);
        return session;
    }

    private async Task Http(IServiceProvider services)
    {
        foreach (var (method, path, body) in new (string, string, object?)[]
        {
            ("GET", Root + "/options", null), ("POST", Sessions, new { requestId = Guid.NewGuid(), passageCode = "introductions-student", passageVersion = 1 }),
            ("GET", Sessions, null), ("GET", Sessions + "/1", null), ("POST", Sessions + "/1/items/1/answer", new { selectedOptionIndex = 0, version = 1 }),
            ("POST", Sessions + "/1/abandon", new { version = 1 }), ("GET", Progress, null), ("GET", Progress + "/summary", null), ("GET", Progress + "/1", null)
        }) using (await Send(method, path, body, 401, 0, "none")) { }
        foreach (var raw in new[] { "{}", "{\"requestId\":null}", "{\"requestId\":\"00000000-0000-0000-0000-000000000000\",\"passageCode\":\"introductions-student\",\"passageVersion\":1}",
            "{\"requestId\":\"11111111-1111-1111-1111-111111111111\",\"passageCode\":\"introductions-student\"}",
            "{\"requestId\":\"11111111-1111-1111-1111-111111111111\",\"passageCode\":\"introductions-student\",\"passageVersion\":1,\"userId\":7000}" })
            using (await Send("POST", Sessions, raw, 400, 0)) { }
        foreach (var count in new[] { 0, 101 })
            using (await Send("POST", Sessions, new { requestId = Guid.NewGuid(), passageCode = "introductions-student", passageVersion = 1, questionCount = count }, 400, 0)) { }
        foreach (var query in new[] { "pageSize=0", "pageSize=101", "before=-1", "before=9223372036854775808", "status=99", "passageCode=%21" })
            using (await Send("GET", Sessions + "?" + query, status: 400, queries: 0)) { }
        foreach (var query in new[] { "pageSize=0", "pageSize=101", "after=bad" })
            using (await Send("GET", Progress + "?" + query, status: 400, queries: 0)) { }
        using (await Send("POST", Sessions, new string(' ', 4200) + "{}", 413, 0)) { }
        var options = await Read<ReadingPracticeOptionsDto>(await Send("GET", Root + "/options"));
        Check.That(options.Passages.Count == 10 && options.Passages.All(row => row.AvailableQuestionCount == 5 && row.CanStart && row.TranslationLocale == "vi" && row.Version == 1) &&
            options.MinQuestionCount == 1 && options.MaxQuestionCount == 100 && options.DefaultQuestionCount == 5, "Options expose complete German seed, locale and count boundaries.");
        var optionsPage = await Read<ReadingPracticeOptionsDto>(await Send("GET", Root + "/options?pageSize=1"));
        var optionsNext = await Read<ReadingPracticeOptionsDto>(await Send("GET", Root + "/options?pageSize=1&after=" + Uri.EscapeDataString(optionsPage.NextCursor!)));
        Check.That(optionsPage.Passages.Count == 1 && optionsNext.Passages.Count == 1 && optionsPage.Passages[0].Id != optionsNext.Passages[0].Id,
            "Options are bounded before question counting and support keyset pagination.");
        using (await Send("GET", Root.Replace("7002", "7001") + "/options")) { }
        using (await Send("GET", Root + "/options", status: 404, user: "b")) { }
        using (await Send("GET", Sessions, status: 404, queries: 2, user: "b")) { }
        using (await Send("GET", Progress, status: 404, queries: 2, user: "b")) { }
        using (await Send("GET", Progress + "/summary", status: 404, user: "b")) { }
        using (await Send("POST", Sessions, new { requestId = Guid.NewGuid(), passageCode = "introductions-student", passageVersion = 2 }, 409, 2)) { }
        using (await Send("POST", Sessions, new { requestId = Guid.NewGuid(), passageCode = "introductions-student", passageVersion = 1, questionCount = 6 }, 400, 3)) { }
        var requestId = Guid.NewGuid();
        var first = await Start(requestId: requestId);
        Check.That(first.Items.Count == 5 && first.Body.Length > 0 && first.TranslatedBody?.Length > 0 && first.Items.All(row => row.CorrectOptionIndex == null && row.Explanation == null && row.IsCorrect == null), "New snapshot includes body and questions while unrevealed feedback stays null.");
        var retry = await Start(requestId: requestId, queries: 1);
        Check.That(retry.Session.Id == first.Session.Id && retry.Session.Version == first.Session.Version, "Same request ID returns the original issued snapshot.");
        using (await Send("POST", Sessions, new { requestId, passageCode = "introductions-student", passageVersion = 1, questionCount = 1 }, 409)) { }
        using (await Send("POST", Sessions, new { requestId, passageCode = "introductions-family", passageVersion = 1, questionCount = 5 }, 409)) { }
        using (await Send("POST", Sessions, new { requestId, passageCode = "introductions-student", passageVersion = 2, questionCount = 5 }, 409)) { }
        var detail = await Read<ReadingPracticeSessionDto>(await Send("GET", Sessions + "/" + first.Session.Id));
        Check.That(detail.Session.Id == first.Session.Id && detail.Items.Select(row => row.Id).SequenceEqual(first.Items.Select(row => row.Id)), "Detail restores the same question order.");
        using (await Send("GET", Sessions + "/" + first.Session.Id, status: 404, user: "b")) { }
        using (await Send("GET", Sessions.Replace("7002", "7001") + "/" + first.Session.Id, status: 404)) { }
        var firstItem = first.Items[0];
        foreach (var raw in new[] { "{}", "{\"version\":1}", "{\"selectedOptionIndex\":0}", "{\"selectedOptionIndex\":4,\"version\":1}", "{\"selectedOptionIndex\":0,\"version\":1,\"correctOptionIndex\":0}" })
            using (await Send("POST", Sessions + "/" + first.Session.Id + "/items/" + firstItem.Id + "/answer", raw, 400, 0)) { }
        var answered = await Answer(first, firstItem, 0);
        var same = await Answer(answered, answered.Items[0], 0, queries: 2);
        Check.That(same.Session.Version == answered.Session.Version && same.Session.AnsweredCount == 1 && same.Items[0].Explanation?.Length > 0 && same.Items.Skip(1).All(row => row.Explanation == null), "Answer retry is a no-op and feedback is exposed only for answered questions.");
        using (await Send("POST", Sessions + "/" + first.Session.Id + "/items/" + firstItem.Id + "/answer", new { selectedOptionIndex = 0, version = 1 }, 409)) { }
        using (await Send("POST", Sessions + "/" + first.Session.Id + "/items/" + firstItem.Id + "/answer", new { selectedOptionIndex = 1, version = answered.Session.Version }, 409)) { }
        var done = await Complete(services, answered);
        Check.That(done.Session.Status == ReadingPracticeSessionStatus.Completed && done.Session.ProgressRecordedAt.HasValue && done.Session.Version == 7 && done.Items.All(row => row.Explanation != null), "Final answer atomically completes the root, records receipt and reveals feedback.");
        var summary = await Read<ReadingPassageProgressSummaryDto>(await Send("GET", Progress + "/summary"));
        Check.That(summary.TotalPassageCount == 10 && summary.PracticedPassageCount == 1 && summary.CompletedSessionCount == 1 && summary.AnsweredQuestionCount == 5, "Summary records completed reading practice.");
        var progress = await Read<ReadingPassageProgressDto>(await Send("GET", Progress + "/" + done.Session.ReadingPassageId));
        Check.That(progress.CompletedSessionCount == 1 && progress.Version == 2 && progress.AvailableQuestionCount == 5, "Passage detail combines catalog availability and owned progress.");
        using (await Send("POST", Sessions + "/" + done.Session.Id + "/abandon", new { version = done.Session.Version }, 409)) { }
        var unfinished = await Start("routine-weekday");
        var today = await Read<TodayOverviewDto>(await Send("GET", Profile + "/today", queries: 2));
        var card = today.ContinueLearning.Single(row => row.Kind == TodayPracticeKind.Reading && row.Id == unfinished.Session.Id);
        Check.That(card.ScopeId == unfinished.Session.ReadingPassageId && card.ScopeCode == unfinished.Session.PassageCode && card.ScopeName == unfinished.Session.Title &&
            today.Progress.Reading.CompletedSessionCount == summary.CompletedSessionCount, "Today includes reading totals and opens the exact snapshot session.");
        var abandoned = await Read<ReadingPracticeSessionDto>(await Send("POST", Sessions + "/" + unfinished.Session.Id + "/abandon", new { version = unfinished.Session.Version }, queries: 2));
        var abandonedRetry = await Read<ReadingPracticeSessionDto>(await Send("POST", Sessions + "/" + abandoned.Session.Id + "/abandon", new { version = abandoned.Session.Version }, queries: 2));
        Check.That(abandonedRetry.Session.Version == abandoned.Session.Version && abandoned.Session.Status == ReadingPracticeSessionStatus.Abandoned, "Abandon retry preserves terminal history.");
        using (await Send("POST", Sessions + "/" + abandoned.Session.Id + "/items/" + abandoned.Items[0].Id + "/answer", new { selectedOptionIndex = 0, version = abandoned.Session.Version }, 409)) { }
        var one = await Start("shopping-cafe", count: 1);
        one = await Complete(services, one, incorrect: 1);
        Check.That(one.Session.IncorrectCount == 1 && one.Session.AccuracyPercentage == 0, "One-question sessions support incorrect answers and complete normally.");
        var histories = new List<ReadingPracticeSessionSummaryDto>(); string? cursor = null;
        do
        {
            var page = await Read<ReadingPracticeSessionPage>(await Send("GET", Sessions + "?pageSize=1" + (cursor is null ? "" : "&before=" + cursor)));
            histories.AddRange(page.Items); cursor = page.NextCursor;
        } while (cursor is not null);
        Check.That(histories.Count == 3 && histories.Select(row => row.Id).Distinct().Count() == 3, "History keyset pages have no duplicates.");
        var completedOnly = await Read<ReadingPracticeSessionPage>(await Send("GET", Sessions + "?status=Completed&passageCode=shopping-cafe"));
        Check.That(completedOnly.Items.Count == 1 && completedOnly.Items[0].Id == one.Session.Id, "History supports status and passage filters.");
        var progressPage = await Read<ReadingPassageProgressPage>(await Send("GET", Progress + "?pageSize=1"));
        Check.That(progressPage.NextCursor != null && progressPage.Items.Count == 1, "Progress uses catalog keyset pagination.");
        using (await Send("GET", Progress + "?after=" + Uri.EscapeDataString(progressPage.NextCursor!))) { }
        var races = await Task.WhenAll(Enumerable.Range(0, 2).Select(_ => Start("travel-train-day-trip", requestId: Guid.Parse("33333333-3333-3333-3333-333333333333"), queries: null)));
        Check.That(races[0].Session.Id == races[1].Session.Id, "Concurrent duplicate creates commit one session.");
        var a = await Start("travel-bus-to-school", count: 1); var b = await Start("travel-bus-to-school", count: 1);
        var completed = await Task.WhenAll(Complete(services, a), Complete(services, b));
        var shared = await Read<ReadingPassageProgressDto>(await Send("GET", Progress + "/" + a.Session.ReadingPassageId));
        Check.That(shared.CompletedSessionCount == 2 && completed.All(row => row.Session.ProgressRecordedAt != null), "Concurrent final answers share summary locking without losing increments.");
        var target = await Start("work-flower-shop");
        var collisions = await Task.WhenAll(Enumerable.Range(0, 2).Select(index => Send("POST", Sessions + "/" + target.Session.Id + "/items/" + target.Items[index].Id + "/answer",
            new { selectedOptionIndex = 0, version = 1 }, status: -1, queries: null)));
        Check.That(collisions.Count(row => row.IsSuccessStatusCode) == 1 && collisions.Count(row => (int)row.StatusCode == 409) == 1, "Same-root concurrent answers have one winner and one conflict.");
        foreach (var response in collisions) response.Dispose();
    }

    private async Task Eligibility(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var now = services.GetRequiredService<TestClock>().GetUtcNow();
        var path = Sessions.Replace("7002", "7003");
        var empty = await Read<ReadingPracticeOptionsDto>(await Send("GET", Root.Replace("7002", "7003") + "/options"));
        Check.That(empty.Passages.Count == 0, "Enabled language without reading content returns empty options.");
        var passage = ReadingPassage.Create(9600001, 7600, "custom", "Texto", "Ana estudia español.", true, 0, now);
        var question = ReadingQuestion.Create(9600002, passage, "who", "¿Quién estudia?", ["Ana", "Juan"], 0, true, 0, now);
        var english = ReadingQuestionTranslation.Create(9600003, question, "en", "Who studies?", ["Ana", "Juan"], "Ana studies.", now);
        var vi = ReadingQuestionTranslation.Create(9600004, question, "vi", "Ai học?", ["Ana", "Juan"], "Ana học.", now);
        db.ReadingPassages.Add(passage); db.ReadingQuestions.Add(question); db.ReadingQuestionTranslations.AddRange(english, vi);
        await db.SaveChangesAsync();
        var native = await Start("custom", 1, path: path);
        Check.That(native.TranslatedBody == null && native.TranslationLocale == null && native.Items[0].TranslationLocale == "vi", "Native-only passage snapshots work with translated question feedback.");
        using (await Send("POST", path + "/" + native.Session.Id + "/items/" + native.Items[0].Id + "/answer", new { selectedOptionIndex = 2, version = 1 }, 400)) { }
        question.Update(passage, "¿Quién?", ["Ana", "Juan"], 1, true, 0, now);
        await db.SaveChangesAsync();
        var noCurrent = await Read<ReadingPracticeOptionsDto>(await Send("GET", Root.Replace("7002", "7003") + "/options"));
        Check.That(noCurrent.Passages.Single().AvailableQuestionCount == 0, "Stale question translations are excluded consistently from options.");
        english.Update(question, "Who?", ["Ana", "Juan"], "Juan.", now);
        await db.SaveChangesAsync();
        var fallback = await Start("custom", 1, path: path);
        Check.That(fallback.Items.Single().TranslationLocale == "en", "Stale preferred translation uses current English fallback.");
        passage.Update("New", "Juan estudia español.", false, 0, now);
        await db.SaveChangesAsync();
        var replay = await Start("custom", 1, requestId: fallback.Session.RequestId, path: path, queries: 1);
        Check.That(replay.Body == fallback.Body && replay.Session.PassageVersion == 1, "Create retry preserves historical snapshots after source updates and hiding.");
        var response = await Read<ReadingPracticeSessionDto>(await Send("POST", path + "/" + native.Session.Id + "/items/" + native.Items[0].Id + "/answer", new { selectedOptionIndex = 0, version = 1 }, queries: 5));
        Check.That(response.Session.CorrectCount == 1 && response.Items[0].Explanation == "Ana học.", "Issued snapshots grade against their original answer and explanation after edits.");
        var history = await Read<ReadingPassageProgressDto>(await Send("GET", Progress.Replace("7002", "7003") + "/" + passage.Id));
        Check.That(!history.IsAvailable && history.CompletedSessionCount == 1, "Hidden passage retains historical progress.");
        var large = ReadingPassage.Create(9610000, 7600, "large", "Texto", "Ana estudia español.", true, 1, now);
        db.ReadingPassages.Add(large);
        for (var index = 0; index < 100; index++)
        {
            var source = ReadingQuestion.Create(9610100 + index, large, $"question-{index}", "¿Quién?", ["Ana", "Juan"], 0, true, index, now);
            db.ReadingQuestions.Add(source);
            db.ReadingQuestionTranslations.Add(ReadingQuestionTranslation.Create(9611000 + index, source, "vi", "Ai?", ["Ana", "Juan"], "Ana.", now));
        }
        await db.SaveChangesAsync();
        var maximum = await Start("large", 100, path: path);
        Check.That(maximum.Items.Count == 100 && maximum.Session.QuestionCount == 100 && maximum.Items.All(row => row.Explanation == null),
            "The maximum 100-question session is issued atomically with one batch and unrevealed answers.");
        var maximumDetail = await Read<ReadingPracticeSessionDto>(await Send("GET", path + "/" + maximum.Session.Id));
        Check.That(maximumDetail.Items.Count == 100, "A maximum-sized snapshot restores in one SELECT.");
        await db.Languages.Where(row => row.Id == 7600).ExecuteUpdateAsync(set => set.SetProperty(row => row.IsEnabled, false));
        using (await Send("GET", Root.Replace("7002", "7003") + "/options", status: 404)) { }
        using (await Send("GET", path + "/" + fallback.Session.Id)) { }
    }
}
