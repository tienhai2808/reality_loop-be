using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Application.Reading.Models;
using Domain.Languages;
using Domain.Reading;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Reading.Tests;

internal sealed class ApiChecks(HttpClient client, SqlCommandCounter counter)
{
    private const string Root = "/api/v1/languages/ja/reading-passages";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    internal static async Task RunAsync(string database)
    {
        await using var app = TestApiHost.Build(database);
        await app.StartAsync();
        using var client = TestApiHost.Client(app);
        var checks = new ApiChecks(client, app.Services.GetRequiredService<SqlCommandCounter>());
        await using var db = ModelChecks.Context(database);
        var before = await Fingerprint(db);
        await checks.Catalog(db);
        Check.That(before == await Fingerprint(db), "Catalog and self-check leave content and personal tables unchanged.");
        await checks.Revisions(db);
        await app.StopAsync();
        await using var limited = TestApiHost.Build(database, 1);
        await limited.StartAsync();
        using var limitedClient = TestApiHost.Client(limited);
        var rate = new ApiChecks(limitedClient, limited.Services.GetRequiredService<SqlCommandCounter>());
        using (await rate.Send("GET", Root, queries: 1)) { }
        using (var response = await rate.Send("GET", Root, status: 429, queries: 0))
            Check.That(response.Headers.RetryAfter is not null, "Rate limit supplies Retry-After.");
        await limited.StopAsync();
    }

    private async Task<HttpResponseMessage> Send(string method, string path, object? body = null, int status = 200,
        int queries = 1, string user = "a")
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), path);
        if (user != "none") request.Headers.Authorization = new("Bearer", "reading-test-" + user);
        var key = Guid.NewGuid().ToString("N");
        request.Headers.Add("X-Test-Query", key);
        if (body is string raw) request.Content = new StringContent(raw, Encoding.UTF8, "application/json");
        else if (body is not null) request.Content = JsonContent.Create(body);
        var response = await client.SendAsync(request);
        var text = await response.Content.ReadAsStringAsync();
        Check.That((int)response.StatusCode == status, $"{method} {path}: expected {status}, got {(int)response.StatusCode}: {text}");
        Check.That(counter.Count(key) == queries, $"SQL budget: expected {queries}, got {counter.Count(key)}.\n{counter.Sql(key)}");
        if (response.IsSuccessStatusCode) Check.That(response.Headers.CacheControl?.NoStore == true, "Reading responses use no-store.");
        return response;
    }

    private static async Task<T> Read<T>(HttpResponseMessage response)
    { using (response) return (await response.Content.ReadFromJsonAsync<T>(Json))!; }

    private static object Answer(ReadingQuestionDto question, int index) => new
    {
        questionId = question.Id, selectedOptionIndex = index, question.Version,
        question.TranslationLocale, question.TranslationVersion
    };
    private static object Submission(long version, params object[] answers) => new { passageVersion = version, locale = "vi", answers };
    // Keep response disposal in one place while retaining status and query-budget checks.
    private async Task<ReadingQuestionPage> Page(string path, long version = 1, string locale = "vi", string query = "") =>
        await Read<ReadingQuestionPage>(await Send("GET", $"{path}/questions?passageVersion={version}&locale={locale}{query}"));

    private async Task Catalog(ApplicationDbContext db)
    {
        const string detail = Root + "/introductions-student";
        foreach (var (method, path, body) in new (string, string, object?)[]
        {
            ("GET", Root, null), ("GET", detail, null), ("GET", detail + "/questions?passageVersion=1", null),
            ("POST", detail + "/practice/check", new { passageVersion = 1, answers = Array.Empty<object>() })
        }) using (await Send(method, path, body, 401, 0, "none")) { }
        foreach (var query in new[] { "pageSize=0", "pageSize=101", "after=bad", "after=0:-1", "locale=%21", "locale=v" })
            using (await Send("GET", Root + "?" + query, status: 400, queries: 0)) { }
        foreach (var query in new[] { "", "passageVersion=0", "passageVersion=-1", "passageVersion=bad", "passageVersion=1&pageSize=101", "passageVersion=1&after=bad" })
            using (await Send("GET", detail + "/questions?" + query, status: 400, queries: 0)) { }
        using (await Send("GET", "/api/v1/languages/!/reading-passages", status: 400, queries: 0)) { }
        using (await Send("GET", Root + "/bad_code", status: 400, queries: 0)) { }
        foreach (var raw in new[] { "{}", "null", "{\"passageVersion\":1,\"answers\":null}", "{\"passageVersion\":1,\"answers\":[null]}",
            "{\"passageVersion\":1,\"answers\":[]}", "{\"passageVersion\":1,\"answers\":[],\"userId\":7000}",
            "{\"passageVersion\":1,\"answers\":[{\"questionId\":\"1\",\"version\":1,\"translationLocale\":\"vi\",\"translationVersion\":1}]}",
            "{\"passageVersion\":1,\"answers\":[{\"questionId\":\"1\",\"selectedOptionIndex\":0,\"version\":1,\"translationLocale\":\"vi\",\"translationVersion\":1,\"correctOptionIndex\":0}]}" })
            using (await Send("POST", detail + "/practice/check", raw, 400, 0)) { }
        foreach (var invalid in new object[]
        {
            new { questionId = "-1", selectedOptionIndex = 0, version = 1, translationLocale = "vi", translationVersion = 1 },
            new { questionId = "9223372036854775808", selectedOptionIndex = 0, version = 1, translationLocale = "vi", translationVersion = 1 },
            new { questionId = "1", selectedOptionIndex = 4, version = 1, translationLocale = "vi", translationVersion = 1 },
            new { questionId = "1", selectedOptionIndex = -1, version = 1, translationLocale = "vi", translationVersion = 1 },
            new { questionId = "1", selectedOptionIndex = 0, version = 0, translationLocale = "vi", translationVersion = 1 },
            new { questionId = "1", selectedOptionIndex = 0, version = 1, translationLocale = "de", translationVersion = 1 },
            new { questionId = "1", selectedOptionIndex = 0, version = 1, translationLocale = "vi", translationVersion = 0 }
        }) using (await Send("POST", detail + "/practice/check", Submission(1, invalid), 400, 0)) { }
        using (await Send("POST", detail + "/practice/check", new string(' ', 33000) + "{}", 413, 0)) { }

        foreach (var language in new[] { "ja", "de" })
        {
            var root = $"/api/v1/languages/{language}/reading-passages";
            var all = new List<ReadingPassageSummaryDto>();
            string? cursor = null;
            do
            {
                var list = await Read<ReadingPassagePage>(await Send("GET", root + "?locale=vi&pageSize=3" + (cursor is null ? "" : "&after=" + Uri.EscapeDataString(cursor))));
                all.AddRange(list.Items); cursor = list.NextCursor;
            } while (cursor is not null);
            Check.That(all.Count == 10 && all.Select(row => row.Id).Distinct().Count() == 10 && all.All(row => row.AvailableQuestionCount == 5 && row.CanPractice && row.TranslationLocale == "vi"), "Seed catalog is complete and keyset pages have no duplicates.");
            foreach (var passage in all)
            {
                var path = root + "/" + passage.Code;
                var text = await Read<ReadingPassageDto>(await Send("GET", path + "?locale=vi"));
                Check.That(text.Body.Length > 0 && text.TranslatedBody?.Length > 0 && text.TranslationVersion == 1 && text.Passage.Version == 1, "Detail returns native text and coherent translation.");
                var questions = new List<ReadingQuestionDto>(); cursor = null;
                do
                {
                    var page = await Page(path, query: "&pageSize=2" + (cursor is null ? "" : "&after=" + Uri.EscapeDataString(cursor)));
                    Check.That(page.PassageId == passage.Id && page.PassageVersion == 1 && page.RequestedLocale == "vi", "Question pages retain source passage and requested locale.");
                    questions.AddRange(page.Items); cursor = page.NextCursor;
                } while (cursor is not null);
                Check.That(questions.Count == 5 && questions.Select(row => row.Id).Distinct().Count() == 5, "All questions are reachable by keyset pagination.");
                var ids = questions.Select(row => long.Parse(row.Id)).ToArray();
                var correct = await db.ReadingQuestions.AsNoTracking().Where(row => ids.Contains(row.Id)).ToDictionaryAsync(row => row.Id, row => row.CorrectOptionIndex);
                var reversed = questions.AsEnumerable().Reverse().ToArray();
                var submitted = reversed.Select((row, index) => Answer(row, index == 0 ? (correct[long.Parse(row.Id)] + 1) % row.Options.Count : correct[long.Parse(row.Id)])).ToArray();
                var result = await Read<ReadingPracticeResultDto>(await Send("POST", path + "/practice/check", Submission(1, submitted)));
                Check.That(result.QuestionCount == 5 && result.CorrectCount == 4 && result.IncorrectCount == 1 && result.AccuracyPercentage == 80 && result.Items.Select(row => row.QuestionId).SequenceEqual(reversed.Select(row => row.Id)), "Canonical scoring preserves request order and computes batch accuracy.");
                Check.That(result.Items.All(row => row.CorrectAnswer.Length > 0 && row.Explanation.Length > 0 && row.TranslationLocale == "vi"), "Scoring returns localized answers and explanations.");
            }
        }
        var pageVi = await Page(detail);
        using (var response = await Send("GET", detail + "/questions?passageVersion=1"))
        {
            var raw = await response.Content.ReadAsStringAsync();
            Check.That(!raw.Contains("correctOptionIndex") && !raw.Contains("explanation") && raw.Contains("\"requestedLocale\":\"en\""), "Question responses hide answers/explanations and default locale is English.");
        }
        var fallback = await Page(detail, locale: "fr");
        Check.That(fallback.Items.All(row => row.TranslationLocale == "en" && row.IsTranslationFallback), "Unavailable requested locale uses current English fallback.");
        var fallbackDetail = await Read<ReadingPassageDto>(await Send("GET", detail + "?locale=fr"));
        Check.That(fallbackDetail.Passage.TranslationLocale == "en" && fallbackDetail.Passage.IsTranslationFallback, "Passage localization follows the same fallback.");
        var first = pageVi.Items[0];
        using (await Send("POST", detail + "/practice/check", Submission(1, Answer(first, 0)))) { }
        using (await Send("POST", detail + "/practice/check", Submission(1, Answer(first, 0), Answer(first, 1)), 400, 0)) { }
        using (await Send("POST", detail + "/practice/check", Submission(1, Enumerable.Repeat(Answer(first, 0), 101).ToArray()), 400, 0)) { }
        using (await Send("POST", detail + "/practice/check", Submission(1, Answer(first with { Id = "1" }, 0)), 404)) { }
        using (await Send("POST", Root + "/routine-weekday/practice/check", Submission(1, Answer(first, 0)), 404)) { }
        using (await Send("POST", "/api/v1/languages/de/reading-passages/introductions-student/practice/check", Submission(1, Answer(first, 0)), 404)) { }
        using (await Send("GET", detail + "/questions?passageVersion=2", status: 409)) { }
        using (await Send("POST", detail + "/practice/check", Submission(2, Answer(first, 0)), 409)) { }
        using (await Send("GET", Root, user: "b")) { }
        using (await Send("GET", Root + "/missing", status: 404)) { }
        using (await Send("GET", Root + "/missing/questions?passageVersion=1", status: 404)) { }
        using (await Send("POST", Root + "/missing/practice/check", Submission(1, Answer(first, 0)), 404)) { }
        using (await Send("GET", "/api/v1/languages/zz/reading-passages", status: 404, queries: 2)) { }
        Check.That(db.ChangeTracker.Entries().Count() == 0 && !db.Database.HasPendingModelChanges(), "Read paths leave no tracked changes or pending migration.");
    }

    private async Task Revisions(ApplicationDbContext db)
    {
        var now = new DateTimeOffset(2026, 12, 18, 18, 0, 0, TimeSpan.Zero);
        var language = Language.Create(9100000, "es", "Español", true, 99, now);
        var passage = ReadingPassage.Create(9100001, language.Id, "custom", "Título", "Un texto breve.", true, 0, now);
        var question = ReadingQuestion.Create(9100002, passage, "where", "¿Dónde?", ["Aquí", "Allí"], 0, true, 0, now);
        db.Languages.Add(language); db.ReadingPassages.Add(passage); db.ReadingQuestions.Add(question);
        await db.SaveChangesAsync();
        const string path = "/api/v1/languages/es/reading-passages/custom";
        var native = await Read<ReadingPassageDto>(await Send("GET", path + "?locale=vi"));
        Check.That(native.TranslatedBody is null && native.Passage.TranslationLocale is null && !native.Passage.CanPractice && native.Passage.Title == "Título", "Native content remains available while missing translations prevent unusable practice.");
        Check.That((await Page(path)).Items.Count == 0, "An empty question page keeps the passage anchor.");
        var invented = new ReadingQuestionDto(question.Id.ToString(), question.Code, "?", ["a", "b"], "vi", false, 0, 1, 1);
        using (await Send("POST", path + "/practice/check", Submission(1, Answer(invented, 0)), 404)) { }
        var vi = ReadingQuestionTranslation.Create(9100003, question, "vi", "Ở đâu?", ["Đây", "Kia"], "Ở đây.", now);
        var en = ReadingQuestionTranslation.Create(9100004, question, "en", "Where?", ["Here", "There"], "It is here.", now);
        var pt = ReadingPassageTranslation.Create(9100005, passage, "en", "Title", "A short text.", null, now);
        db.ReadingQuestionTranslations.AddRange(vi, en); db.ReadingPassageTranslations.Add(pt);
        await db.SaveChangesAsync();
        var issued = (await Page(path)).Items.Single();
        using (await Send("POST", path + "/practice/check", Submission(1, Answer(issued, 2)), 400)) { }
        question.Update(passage, "¿Dónde ahora?", ["Aquí", "Allí"], 1, true, 0, now.AddMinutes(1));
        await db.SaveChangesAsync();
        Check.That((await Page(path)).Items.Count == 0, "Question updates exclude stale translations.");
        using (await Send("POST", path + "/practice/check", Submission(1, Answer(issued, 0)), 409)) { }
        en.Update(question, "Where now?", ["Here", "There"], "It is there.", now.AddMinutes(1));
        await db.SaveChangesAsync();
        var english = (await Page(path)).Items.Single();
        Check.That(english.TranslationLocale == "en" && english.IsTranslationFallback && english.Version == 2 && english.TranslationVersion == 2, "A stale preferred translation falls back to current English.");
        vi.Update(question, "Giờ ở đâu?", ["Đây", "Kia"], "Ở kia.", now.AddMinutes(2));
        await db.SaveChangesAsync();
        var vietnamese = (await Page(path)).Items.Single();
        Check.That(vietnamese.TranslationLocale == "vi", "Refreshed preferred translation is served.");
        var oldEnglish = await Read<ReadingPracticeResultDto>(await Send("POST", path + "/practice/check", Submission(1, Answer(english, 1))));
        Check.That(oldEnglish.CorrectCount == 1 && oldEnglish.Items[0].TranslationLocale == "en", "Previously issued fallback is scored against its exact locale after preferred locale becomes available.");
        en.Update(question, "Where now?", ["Here", "There"], "Updated feedback.", now.AddMinutes(3));
        await db.SaveChangesAsync();
        using (await Send("POST", path + "/practice/check", Submission(1, Answer(english, 1)), 409)) { }
        passage.Update("New title", "Un texto nuevo.", true, 0, now.AddMinutes(4));
        await db.SaveChangesAsync();
        using (await Send("GET", path + "/questions?passageVersion=1", status: 409)) { }
        using (await Send("POST", path + "/practice/check", Submission(1, Answer(vietnamese, 1)), 409)) { }
        var changed = await Read<ReadingPassageDto>(await Send("GET", path + "?locale=vi"));
        Check.That(changed.Passage.Version == 2 && changed.TranslatedBody is null && !changed.Passage.CanPractice, "Passage update hides stale translations and questions.");
        Check.That((await Page(path, 2)).Items.Count == 0, "Current passage with stale questions returns empty anchored page.");
        pt.Update(passage, "New title", "A new text.", null, now.AddMinutes(4));
        question.Update(passage, "¿Dónde?", ["Aquí", "Allí"], 0, true, 0, now.AddMinutes(4));
        vi.Update(question, "Ở đâu?", ["Đây", "Kia"], "Ở đây.", now.AddMinutes(4));
        await db.SaveChangesAsync();
        var current = (await Page(path, 2)).Items.Single();
        using (await Send("POST", path + "/practice/check", Submission(2, Answer(current, 0)))) { }
        await db.Database.ExecuteSqlRawAsync("UPDATE reading_question_translations SET options=ARRAY['a','b','c'] WHERE id=9100003");
        Check.That((await Page(path, 2)).Items.Count == 0, "Mismatched localized choice count is excluded even when revision markers match.");
        using (await Send("POST", path + "/practice/check", Submission(2, Answer(current, 0)), 409)) { }
        await db.Database.ExecuteSqlRawAsync("UPDATE reading_question_translations SET options=ARRAY['Đây','Kia'] WHERE id=9100003");
        await db.Database.ExecuteSqlRawAsync("UPDATE reading_questions SET passage_version=1 WHERE id=9100002");
        using (await Send("POST", path + "/practice/check", Submission(2, Answer(current, 0)), 409)) { }
        await db.Database.ExecuteSqlRawAsync("UPDATE reading_questions SET passage_version=2 WHERE id=9100002");
        await db.Database.ExecuteSqlRawAsync("UPDATE reading_questions SET is_published=false WHERE id=9100002");
        using (await Send("POST", path + "/practice/check", Submission(2, Answer(current, 0)), 404)) { }
        for (var index = 0; index < 100; index++)
        {
            var item = ReadingQuestion.Create(9200000 + index * 2, passage, $"item-{index}", "¿Dónde?", ["Aquí", "Allí"], 1, true, index, now.AddMinutes(4));
            db.ReadingQuestions.Add(item);
            db.ReadingQuestionTranslations.Add(ReadingQuestionTranslation.Create(9200001 + index * 2, item, "vi", "Ở đâu?", ["Đây", "Kia"], "Ở kia.", now.AddMinutes(4)));
        }
        await db.SaveChangesAsync();
        var maximum = await Page(path, 2, query: "&pageSize=100");
        Check.That(maximum.Items.Count == 100 && maximum.NextCursor is null, "A full 100-question page preserves the supported boundary.");
        var batch = Submission(2, maximum.Items.Select(row => Answer(row, 1)).ToArray());
        var fullScore = await Read<ReadingPracticeResultDto>(await Send("POST", path + "/practice/check", batch));
        Check.That(fullScore.CorrectCount == 100 && fullScore.AccuracyPercentage == 100, "The maximum 100-answer batch is graded in one SELECT.");
        var simultaneous = await Task.WhenAll(Enumerable.Range(0, 8).Select(async _ =>
            await Read<ReadingPracticeResultDto>(await Send("POST", path + "/practice/check", batch))));
        Check.That(simultaneous.All(row => row.CorrectCount == 100), "Concurrent read-only submissions receive consistent results.");
        await db.Database.ExecuteSqlRawAsync("UPDATE reading_passages SET is_published=false WHERE id=9100001");
        using (await Send("GET", path, status: 404)) { }
        using (await Send("GET", path + "/questions?passageVersion=2", status: 404)) { }
        Check.That((await Read<ReadingPassagePage>(await Send("GET", "/api/v1/languages/es/reading-passages", queries: 2))).Items.Count == 0, "Enabled language with no published content returns an empty page.");
        language.Update("Español", false, 99, now.AddMinutes(5));
        await db.SaveChangesAsync();
        using (await Send("GET", "/api/v1/languages/es/reading-passages", status: 404, queries: 2)) { }
        using (await Send("GET", path, status: 404)) { }
    }

    private static async Task<string> Fingerprint(ApplicationDbContext db)
    {
        var connection = db.Database.GetDbConnection();
        await db.Database.OpenConnectionAsync();
        var tables = new List<string>();
        await using (var command = connection.CreateCommand())
        {
            command.CommandText = "SELECT tablename FROM pg_tables WHERE schemaname='public' ORDER BY tablename";
            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync()) tables.Add(reader.GetString(0));
        }
        var hashes = new List<string>();
        using var identifiers = new Npgsql.NpgsqlCommandBuilder();
        foreach (var table in tables)
        {
            await using var command = connection.CreateCommand();
            command.CommandText = $"SELECT md5(COALESCE(jsonb_agg(to_jsonb(t) ORDER BY to_jsonb(t)::text)::text,'')) FROM {identifiers.QuoteIdentifier(table)} AS t";
            hashes.Add((string)(await command.ExecuteScalarAsync())!);
        }
        await db.Database.CloseConnectionAsync();
        return string.Join('|', hashes);
    }
}
