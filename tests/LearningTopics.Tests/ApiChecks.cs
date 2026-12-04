using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Application.LearningTopics.Models;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LearningTopics.Tests;

internal static class ApiChecks
{
    private const string Root = "/api/v1/languages/ja/learning-topics";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public static async Task RunAsync(string database)
    {
        await using var app = TestApiHost.Build(database);
        await app.StartAsync();
        using var client = TestApiHost.Client(app);
        var counter = app.Services.GetRequiredService<SqlCommandCounter>();
        async Task<HttpResponseMessage> Send(string method, string path, object? body = null, int status = 200, int? queries = 1, bool authenticated = true)
        {
            using var request = new HttpRequestMessage(new HttpMethod(method), path);
            if (authenticated) request.Headers.Authorization = new("Bearer", "learning-topics-test-a");
            var key = Guid.NewGuid().ToString("N");
            request.Headers.Add("X-Test-Query", key);
            if (body is string raw) request.Content = new StringContent(raw, Encoding.UTF8, "application/json");
            else if (body is not null) request.Content = JsonContent.Create(body);
            var response = await client.SendAsync(request);
            if ((int)response.StatusCode != status)
                throw new InvalidOperationException($"{method} {path} expected {status}, got {(int)response.StatusCode}: {await response.Content.ReadAsStringAsync()}");
            Check.That(true, "HTTP contract status.");
            if (queries.HasValue) Check.That(counter.Count(key) == queries.Value, $"Query budget {method} {path}: expected {queries}, got {counter.Count(key)}.\n{counter.Sql(key)}");
            Check.That(!counter.Sql(key).Contains("INSERT INTO", StringComparison.Ordinal) && !counter.Sql(key).Contains("UPDATE ", StringComparison.Ordinal),
                "Reference and self-check APIs do not write personal state.");
            return response;
        }
        static async Task<T> Read<T>(HttpResponseMessage response)
        {
            using (response) return (await response.Content.ReadFromJsonAsync<T>(Json))!;
        }
        foreach (var path in new[] { Root, Root + "/numbers", Root + "/numbers/items" })
            using (await Send("GET", path, status: 401, queries: 0, authenticated: false)) { }
        using (await Send("POST", Root + "/numbers/practice", new { questionCount = 5 }, 401, 0, false)) { }
        using (await Send("POST", Root + "/numbers/practice/check", new { answers = Array.Empty<object>() }, 401, 0, false)) { }
        var list = await Read<LearningTopicSummaryDto[]>(await Send("GET", Root + "?locale=vi"));
        Check.That(list.Length == 3 && list[0].Code == "numbers" && list[0].Name == "Số đếm" && !list[0].IsTranslationFallback, "Vietnamese topic discovery retains Numbers before the new topics.");
        var fallback = await Read<LearningTopicDto>(await Send("GET", Root + "/numbers?locale=fr"));
        Check.That(fallback.Topic.TranslationLocale == "en" && fallback.Rules.All(rule => rule.TranslationLocale == "en" && rule.IsTranslationFallback), "Topic and rule translations fall back consistently.");
        var detail = await Read<LearningTopicDto>(await Send("GET", Root + "/numbers?locale=vi"));
        Check.That(detail.Rules.Count == 6 && detail.Rules.All(rule => !string.IsNullOrWhiteSpace(rule.Explanation)) &&
            detail.Introduction is not null, "Number lessons expose six ordered explanations.");
        using (await Send("GET", Root.Replace("/ja/", "/fr/"), status: 404, queries: 2)) { }
        using (await Send("GET", Root + "/missing", status: 404)) { }
        using (await Send("GET", Root + "/missing/items", status: 404, queries: 2)) { }
        foreach (var path in new[] { Root + "?locale=vi_XX", Root + "/numbers/items?pageSize=101", Root + "/numbers/items?after=bad", Root + "/!" })
            using (await Send("GET", path, status: 400, queries: 0)) { }

        foreach (var language in new[] { "ja", "de" })
        {
            var root = Root.Replace("/ja/", "/" + language + "/") + "/numbers";
            var items = new List<LearningTopicItemDto>();
            string? cursor = null;
            do
            {
                var page = await Read<LearningTopicItemPage>(await Send("GET", root + "/items?pageSize=13" +
                    (cursor is null ? "" : "&after=" + Uri.EscapeDataString(cursor))));
                items.AddRange(page.Items);
                cursor = page.NextCursor;
            } while (cursor is not null);
            Check.That(items.Count == 58 && items.Select(item => item.Id).Distinct().Count() == 58 &&
                items.Select(item => item.SortOrder).SequenceEqual(Enumerable.Range(0, 58)), "Cursor covers the complete ordered reference for each language.");
            var byValue = items.ToDictionary(item => item.DisplayText);
            if (language == "ja")
                Check.That(byValue["300"].Reading == "さんびゃく" && byValue["600"].Reading == "ろっぴゃく" &&
                    byValue["800"].Reading == "はっぴゃく" && byValue["3000"].Reading == "さんぜん" &&
                    byValue["8000"].Reading == "はっせん" && byValue["100000000"].Reading == "いちおく", "Japanese sound changes and large-number units are correct.");
            else
                Check.That(byValue["16"].Reading == "sechzehn" && byValue["17"].Reading == "siebzehn" &&
                    byValue["21"].Reading == "einundzwanzig" && byValue["30"].Reading == "dreißig" &&
                    byValue["60"].Reading == "sechzig" && byValue["1000000"].Reading == "eine Million", "German shortened stems, ordering and noun capitalization are correct.");
            var practice = await Read<LearningTopicPracticeDto>(await Send("POST", root + "/practice", new { questionCount = 10 }));
            Check.That(practice.Items.Count == 10 && practice.Items.Select(item => item.ItemId).Distinct().Count() == 10 &&
                practice.Items.All(item => item.Options.Count == 4 && item.Options.Distinct().Count() == 4), "Practice supplies ten distinct four-option questions.");
            var reference = items.ToDictionary(item => item.Id);
            Check.That(practice.Items.All(item => item.Options.Count(option => option == reference[item.ItemId].Reading || reference[item.ItemId].AlternativeReadings.Contains(option)) == 1),
                "Each question contains exactly one acceptable option.");
            var answers = practice.Items.Select(item => new LearningTopicAnswerInput(item.ItemId, reference[item.ItemId].Reading,
                item.Version, item.VocabularyVersion)).ToArray();
            var result = await Read<LearningTopicPracticeResultDto>(await Send("POST", root + "/practice/check", new { answers }));
            Check.That(result.CorrectCount == 10 && result.AccuracyPercentage == 100m && result.Items.All(item => item.IsCorrect), "The server grades a full correct submission.");
            answers[0] = answers[0] with { Answer = "incorrect" };
            result = await Read<LearningTopicPracticeResultDto>(await Send("POST", root + "/practice/check", new { answers }));
            Check.That(result.CorrectCount == 9 && result.AccuracyPercentage == 90m && !result.Items[0].IsCorrect &&
                result.Items[0].ExpectedAnswer == reference[answers[0].ItemId].Reading, "Wrong answers receive authoritative feedback and batch scoring.");
            var variants = items.Where(item => item.AlternativeReadings.Count > 0).Concat(items.Where(item => item.AlternativeReadings.Count == 0)).Take(5)
                .Select(item => new LearningTopicAnswerInput(item.Id, item.AlternativeReadings.FirstOrDefault() ?? item.Reading, item.Version, item.VocabularyVersion)).ToArray();
            result = await Read<LearningTopicPracticeResultDto>(await Send("POST", root + "/practice/check", new { answers = variants }));
            Check.That(result.CorrectCount == 5, "Explicit alternative readings are accepted in the HTTP grading path.");
            var stale = answers.Select(answer => answer with { VocabularyVersion = 999 }).ToArray();
            using (await Send("POST", root + "/practice/check", new { answers = stale }, 409)) { }
            using (await Send("POST", root + "/practice/check", new { answers = answers.Select(answer => answer with { ItemId = "1" }).ToArray() }, 400, 0)) { }
            using (await Send("POST", root + "/practice/check", new { answers = answers.Take(4).ToArray() }, 400, 0)) { }
            using (await Send("POST", root + "/practice/check", "{\"answers\":[null,null,null,null,null]}", 400, 0)) { }
            using (await Send("POST", root + "/practice/check", new { answers = answers.Select(answer => answer with { ItemId = "-1" }).ToArray() }, 400, 0)) { }
            using (await Send("POST", root + "/practice/check", new { answers = answers.Select(answer => answer with { Version = 0 }).ToArray() }, 400, 0)) { }
            using (await Send("POST", root + "/practice/check", new { answers = answers.Select(answer => answer with { Answer = " " }).ToArray() }, 400, 0)) { }
            using (await Send("POST", root + "/practice/check", new { answers = answers.Take(5).Select((answer, index) => answer with { ItemId = (90000 + index).ToString() }).ToArray() }, 404)) { }
            using (await Send("POST", root.Replace("/" + language + "/", language == "ja" ? "/de/" : "/ja/") + "/practice/check", new { answers }, 404)) { }
        }
        foreach (var body in new[] { "{\"questionCount\":4}", "{\"questionCount\":11}", "{\"questionCount\":null}", "{\"correctAnswer\":\"a\"}" })
            using (await Send("POST", Root + "/numbers/practice", body, 400, 0)) { }
        using (await Send("POST", Root + "/numbers/practice", "{\"padding\":\"" + new string('x', 9000) + "\"}", 413, 0)) { }
        using (await Send("POST", Root + "/missing/practice", "{}", 404, 2)) { }

        await using (var scope = app.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var entry = await db.VocabularyEntries.SingleAsync(entry => entry.LanguageId == 1563703640068190208L && entry.Code == "ichi");
            entry.Update(entry.Term, entry.Reading, entry.AudioUrl, false, entry.SortOrder, DomainChecks.Now);
            await db.SaveChangesAsync();
        }
        var visible = await Read<LearningTopicItemPage>(await Send("GET", Root + "/numbers/items?pageSize=100"));
        Check.That(visible.Items.Count == 57 && visible.Items.All(item => item.DisplayText != "1"), "Unpublished vocabulary is hidden from reference and practice.");
        await using (var scope = app.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var topic = await db.LearningTopics.SingleAsync(topic => topic.LanguageId == 1563703640068190208L && topic.Code == "numbers");
            topic.Update(topic.NativeName, false, topic.SortOrder, DomainChecks.Now);
            await db.SaveChangesAsync();
        }
        var topics = await Read<LearningTopicSummaryDto[]>(await Send("GET", Root));
        Check.That(topics.Length == 2 && topics.All(topic => topic.Code != "numbers"), "Topic publication controls discovery independently.");
        using (await Send("GET", Root + "/numbers", status: 404)) { }
        using (await Send("POST", Root + "/numbers/practice", "{}", 404, 2)) { }
        await app.StopAsync();
        await using var limited = TestApiHost.Build(database, 1);
        await limited.StartAsync();
        using var limitedClient = TestApiHost.Client(limited);
        limitedClient.DefaultRequestHeaders.Authorization = new("Bearer", "learning-topics-test-a");
        using var accepted = await limitedClient.GetAsync(Root.Replace("/ja/", "/de/"));
        using var blocked = await limitedClient.GetAsync(Root.Replace("/ja/", "/de/") + "/numbers");
        Check.That(accepted.IsSuccessStatusCode && (int)blocked.StatusCode == 429 && blocked.Headers.RetryAfter is not null, "The feature uses the shared content rate limiter.");
        await limited.StopAsync();
    }
}
