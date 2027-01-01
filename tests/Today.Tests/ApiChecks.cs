using System.Data;
using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Common.Interfaces;
using Application.LearningProgress.Models;
using Application.Today.Models;
using Application.VocabularyLearning.Models;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Today.Tests;

internal static class ApiChecks
{
    private const string Profile = "/api/v1/learning-profiles/7001";
    private const string Root = Profile + "/today";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };

    public static async Task RunAsync(string database)
    {
        await using (var connection = new NpgsqlConnection(database))
        {
            await connection.OpenAsync();
            await using var guard = new NpgsqlCommand("SELECT count(*) FROM information_schema.tables WHERE table_schema = 'public'", connection);
            if (Convert.ToInt64(await guard.ExecuteScalarAsync()) != 0) throw new InvalidOperationException("Use an EMPTY isolated today_tests database.");
        }
        await using var app = TestApiHost.Build(database);
        var now = app.Services.GetRequiredService<TestClock>().GetUtcNow();
        var counter = app.Services.GetRequiredService<SqlCommandCounter>();
        var fixture = new Fixture();
        await using (var scope = app.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await db.Database.MigrateAsync();
            await fixture.Seed(db, now);
        }
        await app.StartAsync();
        using var client = TestApiHost.Client(app);
        async Task<(T Value, string Key)> Get<T>(string path, string user = "a", int? budget = null, bool snapshot = false)
        {
            using var request = Request(path, user);
            var key = Guid.NewGuid().ToString("N");
            request.Headers.Add("X-Test-Query", key);
            if (snapshot) request.Headers.Add("X-Test-Snapshot", "yes");
            using var response = await client.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();
            Check.That(response.IsSuccessStatusCode, $"GET {path}: {(int)response.StatusCode}: {body}");
            Check.That(response.Headers.CacheControl?.NoStore == true, "Private Today/summary responses must use no-store.");
            if (budget.HasValue) Check.That(counter.Count(key) == budget, $"SQL budget: expected {budget}, got {counter.Count(key)}:\n{counter.Sql(key)}");
            return (JsonSerializer.Deserialize<T>(body, Json)!, key);
        }
        async Task Reject(string path, int status, int budget, string user = "a")
        {
            using var request = Request(path, user);
            var key = Guid.NewGuid().ToString("N"); request.Headers.Add("X-Test-Query", key);
            using var response = await client.SendAsync(request);
            Check.That((int)response.StatusCode == status, $"Expected HTTP {status} for {path}, got {(int)response.StatusCode}.");
            Check.That(counter.Count(key) == budget, $"Rejected Today request SQL budget expected {budget}, got {counter.Count(key)}.");
        }
        await Reject(Root, 401, 0, "none");
        foreach (var query in new[] { "continueLimit=0", "continueLimit=-1", "continueLimit=21", "continueLimit=abc", "continueLimit=2147483648" })
            await Reject(Root + "?" + query, 400, 0);
        await Reject(Root.Replace("7001", "0"), 404, 0);
        await Reject(Root.Replace("7001", "9999999"), 404, 1);
        await Reject(Root, 404, 1, "b");
        await Reject(Root.Replace("7001", "8001"), 404, 1);
        var fingerprint = await Fingerprint(database);
        var (today, key) = await Get<TodayOverviewDto>(Root, budget: 3);
        Check.That(today.Profile.Id == "7001" && today.Profile.TargetLanguage == "ja" && today.IsLanguageEnabled &&
            today.AsOf == now && today.VocabularyReview.AsOf == now, "Profile and all due calculations share one UTC AsOf.");
        Check.That(today.VocabularyReview.Total == 5 && today.VocabularyReview.New == 2 && today.VocabularyReview.Learning == 1 &&
            today.VocabularyReview.Reviewing == 2 && today.VocabularyReview.Due == 4 && today.VocabularyReview.NextFutureReviewAt == now.AddHours(1),
            "Due includes the exact boundary and excludes future/hidden/foreign-profile cards.");
        var expectedIds = new[] { fixture.ListeningId, fixture.TopicId, fixture.MixedGrammarId, fixture.GrammarId, fixture.WritingId }
            .Select(id => id.ToString(CultureInfo.InvariantCulture)).ToArray();
        Check.That(today.ContinueLearning.Select(row => row.Id).SequenceEqual(expectedIds) && today.HasMoreContinueLearning,
            "Today combines all four practice kinds in recency order with a bounded global page.");
        Check.That(today.ContinueLearning.Select(row => row.AnsweredCount).SequenceEqual(new[] { 4, 3, 0, 2, 1 }) &&
            today.ContinueLearning.All(row => row.UnansweredCount + row.AnsweredCount == row.QuestionCount), "Counts are derived from saved answers without loading snapshots.");
        Check.That(today.ContinueLearning.Single(row => row.Id == fixture.MixedGrammarId.ToString()).ScopeId == null &&
            today.ContinueLearning.Single(row => row.Id == fixture.MixedGrammarId.ToString()).ScopeName == null, "Mixed grammar scope remains nullable.");
        Check.That(today.ContinueLearning.Where(row => row.ScopeId != null).All(row => !string.IsNullOrWhiteSpace(row.ScopeName)), "Resume scopes use localized names.");
        Check.That(counter.Sql(key).Contains("UNION ALL", StringComparison.OrdinalIgnoreCase) && counter.Sql(key).Contains("LIMIT", StringComparison.Ordinal) &&
            !counter.Sql(key).Contains("OFFSET", StringComparison.OrdinalIgnoreCase) && !counter.Sql(key).Contains("audio_url", StringComparison.OrdinalIgnoreCase) &&
            !counter.Sql(key).Contains("correct_option_index", StringComparison.OrdinalIgnoreCase), "SQL bounds every branch/global page and does not fetch answers or audio payloads.");
        await CompareSummaries(today, path => GetBody(client, path));
        var (small, _) = await Get<TodayOverviewDto>(Root + "?continueLimit=1", budget: 3);
        var (large, _) = await Get<TodayOverviewDto>(Root + "?continueLimit=20", budget: 3);
        Check.That(small.ContinueLearning.Count == 1 && small.ContinueLearning[0].Id == expectedIds[0] && small.HasMoreContinueLearning,
            "Limit one retains the globally latest session, not one per module.");
        Check.That(large.ContinueLearning.Count == 6 && !large.HasMoreContinueLearning && large.ContinueLearning[^1].Id == fixture.OlderId.ToString(), "All in-progress roots fit a larger preview; terminal sessions are excluded.");
        foreach (var item in large.ContinueLearning)
        {
            var path = item.Kind switch
            {
                TodayPracticeKind.WritingSystem => Profile + "/practice-sessions/" + item.Id,
                TodayPracticeKind.Grammar => Profile + "/grammar-practice/sessions/" + item.Id,
                TodayPracticeKind.LearningTopic => Profile + "/learning-topic-practice/sessions/" + item.Id,
                TodayPracticeKind.Listening => Profile + "/listening-practice/sessions/" + item.Id,
                _ => throw new InvalidOperationException()
            };
            using var detail = await GetBody(client, path);
            var root = detail.RootElement.GetProperty("session");
            Check.That(root.GetProperty("id").GetString() == item.Id && root.GetProperty("version").GetInt64() == item.Version,
                "Every Today resume card opens the existing detail API with the same ID/version.");
        }
        var (german, _) = await Get<TodayOverviewDto>(Root.Replace("7001", "7002"), budget: 3);
        Check.That(german.Profile.TargetLanguage == "de" && german.VocabularyReview.Total == 1 && german.ContinueLearning.Count == 1 &&
            !german.ContinueLearning.Any(row => expectedIds.Contains(row.Id)), "The same endpoint supports German and isolates profiles of one user.");
        foreach (var profileId in new[] { "7003", "7004" })
        {
            var (empty, _) = await Get<TodayOverviewDto>(Root.Replace("7001", profileId), budget: 3);
            Check.That(empty.ContinueLearning.Count == 0 && !empty.HasMoreContinueLearning && empty.VocabularyReview.Total == 0 &&
                empty.Progress.WritingSystems.Total == 0 && empty.Progress.Grammar.Total == 0 && empty.Progress.LearningTopics.TotalTopicCount == 0 &&
                empty.Progress.Listening.TotalTopicCount == 0 && empty.IsLanguageEnabled == (profileId == "7003"), "Owned empty/unsupported languages return a valid empty overview.");
        }
        Check.That(fingerprint == await Fingerprint(database), "All Today GETs and resume reads leave profile, selection, learning data and histories byte-for-byte unchanged.");
        await using (var scope = app.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await scope.ServiceProvider.GetRequiredService<ITodayReadRepository>().GetAsync(7000, 7001, 5, now, default);
            Check.That(!db.ChangeTracker.Entries().Any() && !db.Database.HasPendingModelChanges(), "Today tracks no entities and requires no schema changes.");
            var profile = await db.LearningProfiles.SingleAsync(row => row.Id == 7001);
            profile.UpdatePreferences(profile.NativeLanguage, "fr", profile.ProficiencyLevel, profile.PrimaryGoal, profile.GoalNote, now);
            await db.SaveChangesAsync();
        }
        var (fallback, _) = await Get<TodayOverviewDto>(Root, budget: 3);
        Check.That(fallback.Profile.ExplanationLanguage == "fr", "Overview reads the current explanation language.");
        await using (var scope = app.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            foreach (var item in fallback.ContinueLearning.Where(row => row.ScopeId != null))
            {
                var scopeId = long.Parse(item.ScopeId!);
                var name = item.Kind switch
                {
                    TodayPracticeKind.WritingSystem => await db.WritingSystemTranslations.Where(row => row.WritingSystemId == scopeId && row.Locale == "en").Select(row => row.Name).SingleAsync(),
                    TodayPracticeKind.Grammar => await db.GrammarPointTranslations.Where(row => row.GrammarPointId == scopeId && row.Locale == "en").Select(row => row.Name).SingleAsync(),
                    _ => await db.LearningTopicTranslations.Where(row => row.LearningTopicId == scopeId && row.Locale == "en").Select(row => row.Name).SingleAsync()
                };
                Check.That(item.ScopeName == name, "Unsupported locale uses the English scope name.");
            }
            var writingScope = long.Parse(fallback.ContinueLearning.Single(row => row.Kind == TodayPracticeKind.WritingSystem).ScopeId!);
            var grammarScope = long.Parse(fallback.ContinueLearning.First(row => row.Kind == TodayPracticeKind.Grammar && row.ScopeId != null).ScopeId!);
            var topicScope = long.Parse(fallback.ContinueLearning.Single(row => row.Kind == TodayPracticeKind.LearningTopic).ScopeId!);
            await db.WritingSystems.Where(row => row.Id == writingScope).ExecuteUpdateAsync(set => set.SetProperty(row => row.IsPublished, false));
            await db.GrammarPoints.Where(row => row.Id == grammarScope).ExecuteUpdateAsync(set => set.SetProperty(row => row.IsPublished, false));
            await db.LearningTopics.Where(row => row.Id == topicScope).ExecuteUpdateAsync(set => set.SetProperty(row => row.IsPublished, false));
            await db.WritingSystemTranslations.Where(row => row.WritingSystemId == writingScope).ExecuteDeleteAsync();
        }
        var (hidden, _) = await Get<TodayOverviewDto>(Root, budget: 3);
        Check.That(hidden.ContinueLearning.Select(row => row.Id).SequenceEqual(expectedIds) && hidden.Progress.LearningTopics.CompletedSessionCount == 1,
            "Unpublishing scope metadata preserves issued resume cards and recorded topic history.");
        await CompareSummaries(hidden, path => GetBody(client, path));
        await using (var scope = app.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var writingCard = hidden.ContinueLearning.Single(row => row.Kind == TodayPracticeKind.WritingSystem);
            var writingScope = long.Parse(writingCard.ScopeId!);
            var nativeName = await db.WritingSystems.Where(row => row.Id == writingScope).Select(row => row.NativeName).SingleAsync();
            Check.That(writingCard.ScopeName == nativeName, "Missing requested/English translation falls back to the native scope name.");
            var tie = now.AddMinutes(-2);
            await db.WritingSystemPracticeSessions.Where(row => row.Id == fixture.WritingId).ExecuteUpdateAsync(set => set.SetProperty(row => row.UpdatedAt, tie));
            await db.GrammarPracticeSessions.Where(row => row.Id == fixture.GrammarId).ExecuteUpdateAsync(set => set.SetProperty(row => row.UpdatedAt, tie));
        }
        var (tied, _) = await Get<TodayOverviewDto>(Root + "?continueLimit=2", budget: 3);
        Check.That(tied.ContinueLearning.Select(row => row.Id).SequenceEqual(new[] { fixture.GrammarId.ToString(), fixture.WritingId.ToString() }) && tied.HasMoreContinueLearning,
            "Equal update timestamps are resolved by descending Snowflake ID across modules.");
        await using (var scope = app.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await db.Languages.Where(row => row.Code == "ja").ExecuteUpdateAsync(set => set.SetProperty(row => row.IsEnabled, false));
        }
        var (disabled, _) = await Get<TodayOverviewDto>(Root, budget: 3);
        Check.That(!disabled.IsLanguageEnabled && disabled.VocabularyReview.Total == 0 && disabled.Progress.WritingSystems.Total == 0 &&
            disabled.Progress.Grammar.Total == 0 && disabled.Progress.LearningTopics.CompletedSessionCount == 1 && disabled.ContinueLearning.Count == 5,
            "Disabled catalog hides live study totals/cards but retains topic progress and resumable snapshots.");
        await CompareSummaries(disabled, path => GetBody(client, path));
        await using (var scope = app.Services.CreateAsyncScope())
            await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Languages.Where(row => row.Code == "ja").ExecuteUpdateAsync(set => set.SetProperty(row => row.IsEnabled, true));
        // Complete a listening session in another transaction precisely between the Today snapshot queries.
        var hook = app.Services.GetRequiredService<SnapshotHook>();
        hook.BeforeContinue = async () =>
        {
            await using var writer = Context(database);
            var session = await writer.ListeningPracticeSessions.Include(row => row.Items).SingleAsync(row => row.Id == fixture.ListeningId);
            var progress = await writer.ListeningTopicProgress.SingleAsync(row => row.LearningProfileId == 7001 && row.LearningTopicId == session.LearningTopicId);
            var last = session.Items.Single(row => row.AnsweredAt == null);
            session.Answer(last.Id, last.CorrectOptionIndex, now);
            progress.RecordCompletedSession(session, now);
            await writer.SaveChangesAsync();
        };
        var (coherent, _) = await Get<TodayOverviewDto>(Root, budget: 3, snapshot: true);
        Check.That(hook.ObservedIsolation == IsolationLevel.RepeatableRead && coherent.Progress.Listening.CompletedSessionCount == 0 &&
            coherent.ContinueLearning.Any(row => row.Id == fixture.ListeningId.ToString()), "All Today read queries observe the same snapshot despite a concurrent completion commit.");
        var (fresh, _) = await Get<TodayOverviewDto>(Root, budget: 3);
        Check.That(fresh.Progress.Listening.CompletedSessionCount == 1 && !fresh.ContinueLearning.Any(row => row.Id == fixture.ListeningId.ToString()),
            "The next request observes both the committed progress and terminal session together.");
        await using (var scope = app.Services.CreateAsyncScope())
            await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Users.Where(user => user.Id == 7000).ExecuteDeleteAsync();
        await Reject(Root, 404, 1);
        var (other, _) = await Get<TodayOverviewDto>(Root.Replace("7001", "8001"), user: "b", budget: 3);
        Check.That(other.ContinueLearning.Count == 1 && other.VocabularyReview.Total == 1, "Deleting one owner preserves the other user's Today data.");
        await app.StopAsync();
        await using var limited = TestApiHost.Build(database, 1);
        await limited.StartAsync();
        using var limitedClient = TestApiHost.Client(limited);
        using (var request = Request(Root.Replace("7001", "8001"), "b"))
        using (var response = await limitedClient.SendAsync(request)) Check.That(response.IsSuccessStatusCode, "First Today call passes the shared profile limiter.");
        using (var request = Request(Root.Replace("7001", "8001"), "b"))
        {
            request.Headers.Add("X-Test-Query", "today-rate-limited");
            using var response = await limitedClient.SendAsync(request);
            Check.That((int)response.StatusCode == 429 && response.Headers.RetryAfter != null &&
                limited.Services.GetRequiredService<SqlCommandCounter>().Count("today-rate-limited") == 0, "Rate limit includes Retry-After and precedes feature SQL.");
        }
        await limited.StopAsync();
    }

    private static ApplicationDbContext Context(string database) => new(new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql(database).Options);
    private static HttpRequestMessage Request(string path, string user)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, path);
        if (user != "none") request.Headers.Authorization = new("Bearer", "today-test-" + user);
        return request;
    }
    private static async Task<JsonDocument> GetBody(HttpClient client, string path)
    {
        using var request = Request(path, "a"); using var response = await client.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();
        Check.That(response.IsSuccessStatusCode, $"Existing module GET {path} failed: {body}");
        return JsonDocument.Parse(body);
    }
    private static async Task CompareSummaries(TodayOverviewDto today, Func<string, Task<JsonDocument>> get)
    {
        using var vocabulary = await get(Profile + "/vocabulary-learning/summary");
        var cards = vocabulary.RootElement.Deserialize<VocabularyLearningSummaryDto>(Json)!;
        Check.That(today.VocabularyReview == cards, "Today vocabulary totals exactly match the existing summary API at the same clock.");
        using var writing = await get(Profile + "/writing-system-progress");
        var systems = writing.RootElement.Deserialize<LearningProgressSummaryDto>(Json)!.WritingSystems;
        Check.That(today.Progress.WritingSystems.Total == systems.Sum(row => row.TotalItems) && today.Progress.WritingSystems.Completed == systems.Sum(row => row.CompletedItems) &&
            today.Progress.WritingSystems.Learning == systems.Sum(row => row.LearningItems), "Writing totals aggregate actual symbol progress, not session scores.");
        using var grammar = await get(Profile + "/grammar-progress");
        var points = grammar.RootElement.Deserialize<GrammarProgressSummaryDto>(Json)!;
        Check.That(today.Progress.Grammar.Total == points.TotalPoints && today.Progress.Grammar.Completed == points.CompletedPoints && today.Progress.Grammar.Learning == points.LearningPoints,
            "Grammar totals use the same published point scope as the existing API.");
        using var topics = await get(Profile + "/learning-topic-progress/summary");
        Check.That(today.Progress.LearningTopics == topics.RootElement.Deserialize<LearningTopicProgressSummaryDto>(Json), "Learning topic summary preserves completed-session semantics.");
        using var listening = await get(Profile + "/listening-topic-progress/summary");
        Check.That(today.Progress.Listening == listening.RootElement.Deserialize<ListeningTopicProgressSummaryDto>(Json), "Listening summary is independent from reading practice.");
    }
    private static async Task<string> Fingerprint(string database)
    {
        await using var connection = new NpgsqlConnection(database); await connection.OpenAsync();
        var hashes = new List<string>();
        foreach (var table in new[] { "learning_profiles", "learning_profile_selections", "vocabulary_learning_progress", "vocabulary_reviews",
            "writing_system_item_progress", "grammar_point_progress", "writing_system_practice_sessions", "writing_system_practice_session_items",
            "grammar_practice_sessions", "grammar_practice_session_items", "learning_topic_practice_sessions", "learning_topic_practice_session_items",
            "learning_topic_progress", "listening_practice_sessions", "listening_practice_session_items", "listening_topic_progress" })
        {
            await using var command = new NpgsqlCommand($"SELECT md5(COALESCE(jsonb_agg(to_jsonb(t) ORDER BY to_jsonb(t)::text)::text, '')) FROM {table} AS t", connection);
            hashes.Add((string)(await command.ExecuteScalarAsync())!);
        }
        return string.Join(':', hashes);
    }
}
