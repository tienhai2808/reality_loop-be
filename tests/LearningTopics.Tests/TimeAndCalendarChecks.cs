using System.Net.Http.Json;
using System.Text.Json;
using Application.LearningTopics.Models;
using Domain.LearningProfiles;
using Domain.Users;
using Domain.VocabularyLearning;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace LearningTopics.Tests;

internal static class TimeAndCalendarChecks
{
    private const long FirstNewId = 1563703640101744640L;
    private const string Previous = "20261202113624_AddNumberLearningTopics";
    private const string Latest = "20261202121556_AddTimeAndCalendarLearningTopics";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public static async Task RunDatabaseAsync(string database)
    {
        await using var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(database, provider => provider.MigrationsHistoryTable("__ef_migrations_history")).Options);
        var migrator = db.GetService<IMigrator>();
        var oldEntries = JsonSerializer.Serialize(await db.VocabularyEntries.AsNoTracking().OrderBy(row => row.Id).ToArrayAsync());
        var oldRules = JsonSerializer.Serialize(await db.PronunciationRules.AsNoTracking().OrderBy(row => row.Id).ToArrayAsync());
        var oldItems = JsonSerializer.Serialize(await db.LearningTopicItems.AsNoTracking().OrderBy(row => row.Id).ToArrayAsync());
        var oldSenses = JsonSerializer.Serialize(await db.VocabularySenses.AsNoTracking().OrderBy(row => row.Id).ToArrayAsync());
        var oldMeanings = JsonSerializer.Serialize(await db.VocabularySenseTranslations.AsNoTracking().OrderBy(row => row.Id).ToArrayAsync());
        await migrator.MigrateAsync(Latest);
        Check.That(!db.Database.HasPendingModelChanges(), "Calendar/time seed agrees with the EF snapshot.");
        Check.That(await db.LearningTopics.CountAsync() == 6 && await db.LearningTopicTranslations.CountAsync() == 12 &&
            await db.LearningTopicItems.CountAsync() == 450 && await db.LearningTopicRules.CountAsync() == 36,
            "Each language now has numbers, calendar and clock-time, with 69 calendar and 98 clock-time items.");
        Check.That(await db.VocabularyEntries.CountAsync() == 770 && await db.VocabularySenses.CountAsync() == 772 &&
            await db.VocabularySenseTranslations.CountAsync() == 1544 && await db.PronunciationRules.CountAsync() == 60 &&
            await db.PronunciationRuleTranslations.CountAsync() == 120, "New sources and bilingual meanings/rules have aligned totals.");
        Check.That(JsonSerializer.Serialize(await db.VocabularyEntries.AsNoTracking().Where(row => row.Id < FirstNewId).OrderBy(row => row.Id).ToArrayAsync()) == oldEntries &&
            JsonSerializer.Serialize(await db.PronunciationRules.AsNoTracking().Where(row => row.Id < FirstNewId).OrderBy(row => row.Id).ToArrayAsync()) == oldRules &&
            JsonSerializer.Serialize(await db.LearningTopicItems.AsNoTracking().Where(row => row.Id < FirstNewId).OrderBy(row => row.Id).ToArrayAsync()) == oldItems &&
            JsonSerializer.Serialize(await db.VocabularySenses.AsNoTracking().Where(row => row.Id < FirstNewId).OrderBy(row => row.Id).ToArrayAsync()) == oldSenses &&
            JsonSerializer.Serialize(await db.VocabularySenseTranslations.AsNoTracking().Where(row => row.Id < FirstNewId).OrderBy(row => row.Id).ToArrayAsync()) == oldMeanings,
            "Upgrade leaves every existing word, meaning, translation, rule and number item unchanged.");
        var entries = await db.VocabularyEntries.AsNoTracking().ToDictionaryAsync(row => row.Id);
        var topics = await db.LearningTopics.AsNoTracking().Where(row => row.Id >= FirstNewId).ToDictionaryAsync(row => row.Id);
        var items = await db.LearningTopicItems.AsNoTracking().Where(row => row.Id >= FirstNewId).ToArrayAsync();
        Check.That(items.Count(row => row.VocabularyEntryId < FirstNewId) == 52, "Fifty-two existing vocabulary sources are reused.");
        foreach (var topic in topics.Values)
        {
            var group = items.Where(row => row.LearningTopicId == topic.Id).OrderBy(row => row.SortOrder).ToArray();
            Check.That(group.Length == (topic.Code == "calendar" ? 69 : 98) &&
                group.All(row => entries[row.VocabularyEntryId].LanguageId == topic.LanguageId), "Each topic has complete, same-language source ownership.");
            if (topic.Code == "calendar")
                Check.That(group.Count(row => row.SortOrder is >= 0 and <= 6) == 7 && group.Count(row => row.SortOrder is >= 10 and <= 21) == 12 &&
                    group.Count(row => row.SortOrder is >= 30 and <= 60) == 31, "Calendar covers all weekdays, months and possible calendar day numbers.");
            else
                Check.That(group.Count(row => row.SortOrder is >= 0 and <= 23) == 24 && group.Count(row => row.SortOrder is >= 30 and <= 89) == 60,
                    "Clock reference covers all 24 hours and all 60 minute values.");
        }
        foreach (var item in items)
        {
            var entry = entries[item.VocabularyEntryId];
            Check.That(item.Accepts(entry.Reading ?? entry.Term, entry) && item.AcceptedAnswers.All(answer => item.Accepts(answer, entry)),
                "Every reference reading and explicitly listed alternative can be graded.");
            Check.That(item.Version == 1 && item.CreatedAt == new DateTimeOffset(2026, 12, 2, 0, 0, 0, TimeSpan.Zero) &&
                item.UpdatedAt == item.CreatedAt, "New reference rows have deterministic UTC timestamp and initial version.");
        }
        var ids = db.GetService<IDesignTimeModel>().Model.GetEntityTypes().SelectMany(type => type.GetSeedData())
            .Select(row => (long)row["Id"]!).ToArray();
        Check.That(ids.Distinct().Count() == ids.Length && ids.All(id => ((id >> 12) & 1023) == 1023), "All seed graph identities remain unique Snowflakes in the reserved generator.");
        var migration = (await db.Database.GetAppliedMigrationsAsync()).Last();
        Check.That(migration == Latest, "Latest migration is applied.");

        // A new sense already used by a learner must block removal, with the migration rolled back atomically.
        db.Users.Add(User.Create(51000, "calendar@test.invalid", "Calendar", "Test", null, DomainChecks.Now));
        var profile = LearningProfile.Create(51001, 51000, "ja", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, DomainChecks.Now);
        db.LearningProfiles.Add(profile);
        var sense = await db.VocabularySenses.AsNoTracking().FirstAsync(row => row.Id >= FirstNewId);
        var source = entries[sense.VocabularyEntryId];
        var language = await db.Languages.AsNoTracking().SingleAsync(row => row.Id == source.LanguageId);
        db.VocabularyLearningProgress.Add(VocabularyLearningProgress.Create(51002, profile, sense, source, language, DomainChecks.Now));
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        try
        {
            await migrator.MigrateAsync(Previous);
            throw new InvalidOperationException("Rollback must preserve vocabulary referenced by a learner.");
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        { Check.That(true, "Learner progress prevents destructive seed rollback."); }
        Check.That(await db.LearningTopics.CountAsync() == 6 && await db.LearningTopicItems.CountAsync() == 450 &&
            await db.VocabularyLearningProgress.CountAsync() == 1 && (await db.Database.GetAppliedMigrationsAsync()).Last() == Latest,
            "A blocked Down restores all changes of this migration and its history row.");
        await db.Users.Where(row => row.Id == 51000).ExecuteDeleteAsync();
        await migrator.MigrateAsync(Previous);
        Check.That(await db.LearningTopics.CountAsync() == 2 && await db.VocabularyEntries.CountAsync() == 488 &&
            await db.LearningTopicItems.CountAsync() == 116 && await db.PronunciationRules.CountAsync() == 36,
            "Down removes calendar/time additions and preserves the Numbers catalog.");
        await migrator.MigrateAsync(Latest);
        await migrator.MigrateAsync(Latest);
        Check.That(await db.VocabularyEntries.CountAsync() == 770 && await db.LearningTopicItems.CountAsync() == 450 &&
            !db.Database.HasPendingModelChanges(), "Down/Up and repeated update preserve stable IDs without duplicates.");
    }

    public static async Task RunApiAsync(string database)
    {
        await using var app = TestApiHost.Build(database);
        await app.StartAsync();
        using var client = TestApiHost.Client(app);
        client.DefaultRequestHeaders.Authorization = new("Bearer", "learning-topics-test-a");
        var counter = app.Services.GetRequiredService<SqlCommandCounter>();
        async Task<T> Send<T>(string method, string path, object? body = null, int status = 200)
        {
            using var request = new HttpRequestMessage(new HttpMethod(method), path);
            var key = Guid.NewGuid().ToString("N");
            request.Headers.Add("X-Test-Query", key);
            if (body is not null) request.Content = JsonContent.Create(body);
            using var response = await client.SendAsync(request);
            if ((int)response.StatusCode != status)
                throw new InvalidOperationException($"{method} {path}: {(int)response.StatusCode} {await response.Content.ReadAsStringAsync()}");
            Check.That(counter.Count(key) == 1, "Calendar/time API needs one content query for reference, sampling or batch grading.");
            Check.That(!counter.Sql(key).Contains("INSERT INTO", StringComparison.Ordinal) && !counter.Sql(key).Contains("UPDATE ", StringComparison.Ordinal),
                "Self-check keeps personal state unchanged.");
            return (await response.Content.ReadFromJsonAsync<T>(Json))!;
        }
        foreach (var language in new[] { "ja", "de" })
        {
            var root = "/api/v1/languages/" + language + "/learning-topics";
            var list = await Send<LearningTopicSummaryDto[]>("GET", root + "?locale=vi");
            Check.That(list.Select(topic => topic.Code).SequenceEqual(new[] { "numbers", "calendar", "clock-time" }) &&
                list.All(topic => topic.TranslationLocale == "vi" && !topic.IsTranslationFallback), "Discovery exposes ordered, localized topics for both languages.");
            var references = new Dictionary<string, List<LearningTopicItemDto>>();
            foreach (var code in new[] { "calendar", "clock-time" })
            {
                var path = root + "/" + code;
                var detail = await Send<LearningTopicDto>("GET", path + "?locale=vi");
                Check.That(detail.Rules.Count == 6 && detail.Rules.All(rule => !rule.IsTranslationFallback &&
                    !string.IsNullOrWhiteSpace(rule.Explanation)) && detail.Introduction is not null, "Each new topic has six complete Vietnamese rules.");
                var fallback = await Send<LearningTopicDto>("GET", path + "?locale=fr");
                Check.That(fallback.Topic.TranslationLocale == "en" && fallback.Rules.All(rule => rule.IsTranslationFallback), "English fallback works for the new topic data.");
                var items = new List<LearningTopicItemDto>();
                string? cursor = null;
                do
                {
                    var page = await Send<LearningTopicItemPage>("GET", path + "/items?pageSize=17" +
                        (cursor is null ? "" : "&after=" + Uri.EscapeDataString(cursor)));
                    items.AddRange(page.Items);
                    cursor = page.NextCursor;
                } while (cursor is not null);
                references[code] = items;
                Check.That(items.Count == (code == "calendar" ? 69 : 98) && items.Select(item => item.Id).Distinct().Count() == items.Count &&
                    items.Select(item => item.SortOrder).SequenceEqual(items.Select(item => item.SortOrder).Order()), "Cursor covers every topic item without duplicates or order gaps at page boundaries.");
                // Grade every primary reading through HTTP in bounded batches, including the final short remainder.
                for (var start = 0; start < items.Count; start += 10)
                {
                    var batch = items.Skip(start).Take(10).ToList();
                    if (batch.Count < 5) batch.AddRange(items.Take(5 - batch.Count));
                    var answers = batch.Select(item => new LearningTopicAnswerInput(item.Id, item.Reading, item.Version, item.VocabularyVersion)).ToArray();
                    var result = await Send<LearningTopicPracticeResultDto>("POST", path + "/practice/check", new { answers });
                    Check.That(result.CorrectCount == batch.Count && result.AccuracyPercentage == 100m, "The full reference is accepted through the production grading endpoint.");
                }
                var variants = items.Where(item => item.AlternativeReadings.Count > 0).Concat(items.Where(item => item.AlternativeReadings.Count == 0)).Take(5).ToArray();
                var variantAnswers = variants.Select(item => new LearningTopicAnswerInput(item.Id,
                    item.AlternativeReadings.FirstOrDefault() ?? item.Reading, item.Version, item.VocabularyVersion)).ToArray();
                var variantResult = await Send<LearningTopicPracticeResultDto>("POST", path + "/practice/check", new { answers = variantAnswers });
                Check.That(variantResult.CorrectCount == 5, "Declared variants are accepted for calendar/time items.");
                var practice = await Send<LearningTopicPracticeDto>("POST", path + "/practice", new { questionCount = 10 });
                var byId = items.ToDictionary(item => item.Id);
                Check.That(practice.Items.Count == 10 && practice.Items.Select(item => item.ItemId).Distinct().Count() == 10 &&
                    practice.Items.All(item => item.Options.Count == 4 && item.Options.Count(option =>
                        option == byId[item.ItemId].Reading || byId[item.ItemId].AlternativeReadings.Contains(option)) == 1),
                    "New topics generate ten distinct questions with one valid choice per question.");
            }
            var calendar = references["calendar"].ToDictionary(item => item.SortOrder);
            var clock = references["clock-time"].ToDictionary(item => item.SortOrder);
            if (language == "ja")
            {
                Check.That(calendar[13].Reading == "しがつ" && calendar[16].Reading == "しちがつ" && calendar[18].Reading == "くがつ" &&
                    calendar[30].Reading == "ついたち" && calendar[33].Reading == "よっか" && calendar[43].Reading == "じゅうよっか" &&
                    calendar[49].Reading == "はつか" && calendar[53].Reading == "にじゅうよっか" && calendar[83].Reading == "にせんよねん",
                    "Japanese month/day/year irregularities remain contextual.");
                Check.That(clock[4].Reading == "よじ" && clock[7].Reading == "しちじ" && clock[9].Reading == "くじ" &&
                    clock[14].Reading == "じゅうよじ" && clock[17].Reading == "じゅうしちじ" && clock[19].Reading == "じゅうくじ" &&
                    clock[31].Reading == "いっぷん" && clock[33].Reading == "さんぷん" && clock[36].Reading == "ろっぷん" &&
                    clock[38].Reading == "はっぷん" && clock[40].Reading == "じゅっぷん" && clock[50].Reading == "にじゅっぷん",
                    "Japanese hours and minute contractions follow their own patterns.");
                var wrong = new[] { (Item: calendar[13], Answer: "よんがつ"), (Item: calendar[33], Answer: "よんにち"),
                    (Item: calendar[49], Answer: "にじゅうにち"), (Item: calendar[83], Answer: "にせんよんねん"), (Item: calendar[16], Answer: "なながつ") };
                var feedback = await Send<LearningTopicPracticeResultDto>("POST", root + "/calendar/practice/check", new
                {
                    answers = wrong.Select(row => new LearningTopicAnswerInput(row.Item.Id, row.Answer, row.Item.Version, row.Item.VocabularyVersion)).ToArray()
                });
                Check.That(feedback.CorrectCount == 0 && feedback.Items.All(item => !item.IsCorrect), "Cardinal readings are rejected where the calendar requires a special reading.");
            }
            else
            {
                Check.That(calendar[30].Reading == "der erste" && calendar[36].Reading == "der siebte" && calendar[37].Reading == "der achte" &&
                    calendar[49].Reading == "der zwanzigste" && calendar[60].Reading == "der einunddreißigste" && calendar[81].Reading == "neunzehnhundertneunundneunzig",
                    "German dates expose contextual ordinal endings and conventional year readings.");
                Check.That(clock[1].Reading == "ein Uhr" && clock[31].Reading == "eins" && clock[102].AlternativeReadings.Contains("halb acht") &&
                    clock[106].AlternativeReadings.Contains("halb drei"), "German hour one differs from minute one; halb refers to the following hour.");
            }
            var crossTopic = references["calendar"].Take(5).Select(item => new LearningTopicAnswerInput(item.Id, item.Reading, item.Version, item.VocabularyVersion)).ToArray();
            await Send<JsonElement>("POST", root + "/clock-time/practice/check", new { answers = crossTopic }, 404);
            await Send<JsonElement>("POST", root + "/calendar/practice/check", new
            {
                answers = crossTopic.Select(answer => answer with { Version = 999 }).ToArray()
            }, 409);
        }
        // One hidden new source must disappear from lookup and sampling without hiding the topic.
        await using (var scope = app.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await db.VocabularyEntries.Where(entry => entry.Code == "calendar-month-4" && entry.LanguageId == 1563703640068190208L)
                .ExecuteUpdateAsync(update => update.SetProperty(entry => entry.IsPublished, false));
        }
        var visible = await Send<LearningTopicItemPage>("GET", "/api/v1/languages/ja/learning-topics/calendar/items?pageSize=100");
        Check.That(visible.Items.Count == 68 && visible.Items.All(item => item.SortOrder != 13), "Unpublished calendar vocabulary is hidden.");
        await using (var scope = app.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await db.VocabularyEntries.Where(entry => entry.Code == "calendar-month-4" && entry.LanguageId == 1563703640068190208L)
                .ExecuteUpdateAsync(update => update.SetProperty(entry => entry.IsPublished, true));
        }
        await app.StopAsync();
    }
}
