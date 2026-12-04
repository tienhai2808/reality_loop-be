using System.Net.Http.Json;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Application.GrammarPractice.Models;
using Application.LearningTopics.Models;
using Domain.GrammarPractice;
using Domain.LearningProfiles;
using Domain.Users;
using Domain.VocabularyLearning;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace LearningTopics.Tests;

internal static class CompletionChecks
{
    private const string Previous = "20261202121556_AddTimeAndCalendarLearningTopics";
    private const string Latest = "20261203035634_CompleteFoundationalLearningContent";
    private const long FirstExercise = 1563703640118521856L;
    private const long FirstTopic = 1563703640126910464L;
    private static readonly DateTimeOffset Now = new(2026, 12, 3, 8, 0, 0, TimeSpan.Zero);
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    { Converters = { new JsonStringEnumConverter() } };
    private static ApplicationDbContext Context(string database) => new(new DbContextOptionsBuilder<ApplicationDbContext>()
        .UseNpgsql(database, provider => provider.MigrationsHistoryTable("__ef_migrations_history")).Options);

    public static void RunModel()
    {
        using var db = Context("Host=localhost;Database=unused;Username=unused");
        var model = db.GetService<IDesignTimeModel>().Model;
        IDictionary<string, object?>[] Rows(string name) => model.GetEntityTypes().Single(type => type.ClrType.Name == name).GetSeedData().ToArray();
        Check.That(Rows("VocabularyEntry").Length == 1300 && Rows("VocabularySense").Length == 1302 && Rows("VocabularySenseTranslation").Length == 2604,
            "All new words have aligned bilingual meanings.");
        Check.That(Rows("LearningTopic").Length == 14 && Rows("LearningTopicItem").Length == 1000 && Rows("PronunciationRule").Length == 108,
            "Seven topics per language include all four daily-life topics.");
        var points = Rows("GrammarPoint").ToDictionary(row => (long)row["Id"]!);
        var exercises = Rows("GrammarExercise");
        Check.That(exercises.Length == 1000 && Rows("GrammarExerciseTranslation").Length == 2000 &&
            exercises.GroupBy(row => row["GrammarPointId"]).Count() == 100 &&
            exercises.GroupBy(row => row["GrammarPointId"]).All(group => group.Count() == 10), "All 100 grammar points have exactly ten questions.");
        foreach (var exercise in exercises)
        {
            var options = (string[])exercise["Options"]!;
            Check.That(((string)exercise["Prompt"]!).Split("{blank}").Length == 2 && options.Length == 4 && options.Distinct().Count() == 4 &&
                (int)exercise["CorrectOptionIndex"]! is >= 0 and < 4 && points.ContainsKey((long)exercise["GrammarPointId"]!),
                "Every exercise has one blank, four distinct choices and a valid source.");
        }
        var allIds = model.GetEntityTypes().SelectMany(type => type.GetSeedData()).Select(row => (long)row["Id"]!).ToArray();
        Check.That(allIds.Distinct().Count() == allIds.Length && allIds.All(id => ((id >> 12) & 1023) == 1023), "Snowflake allocations do not collide anywhere in the seed graph.");
        var assembly = db.GetService<IMigrationsAssembly>();
        var migration = assembly.CreateMigration(assembly.Migrations.Single(row => row.Key == Latest).Value, db.Database.ProviderName!);
        Check.That(migration.UpOperations.All(operation => operation is InsertDataOperation) &&
            migration.UpOperations.Cast<InsertDataOperation>().Sum(operation => operation.Values.GetLength(0)) == 4986,
            "Completion migration only inserts its 4986 content rows.");
        Check.That(!db.Database.HasPendingModelChanges(), "Content matches the generated snapshot.");
        var loader = typeof(ApplicationDbContext).Assembly.GetType("Infrastructure.Persistence.Seeding.Audio.FoundationAudioCatalog")!
            .GetMethod("Load", BindingFlags.Static | BindingFlags.Public)!;
        var audio = (Array)loader.Invoke(null, null)!;
        Check.That(audio.Length == 1491, "All human and synthetic MP3 files pass checksum/header/mapping validation.");
        long[] Targets(string name) => audio.Cast<object>().SelectMany(entry => (long[])entry.GetType().GetProperty(name)!.GetValue(entry)!).ToArray();
        foreach (var (field, entity) in new[] { ("ReadingIds", "WritingSystemItemReading"), ("ExampleIds", "PronunciationExample"), ("VocabularyIds", "VocabularyEntry") })
        {
            var targets = Targets(field);
            Check.That(targets.Distinct().Count() == targets.Length && targets.Order().SequenceEqual(Rows(entity).Select(row => (long)row["Id"]!).Order()),
                "Every writing reading, pronunciation example and vocabulary source has exactly one audio mapping.");
        }
        Check.That(audio.Cast<object>().Count(entry => (string)entry.GetType().GetProperty("SourceKind")!.GetValue(entry)! == "recording") == 101,
            "All 101 existing human recordings remain classified and retained.");
    }

    public static async Task RunDatabaseAsync(string database)
    {
        await using var db = Context(database);
        if ((await db.Database.GetAppliedMigrationsAsync()).Any()) throw new InvalidOperationException("Use an empty isolated test database.");
        var migrator = db.GetService<IMigrator>();
        await migrator.MigrateAsync(Previous);
        var entries = JsonSerializer.Serialize(await db.VocabularyEntries.AsNoTracking().OrderBy(row => row.Id).ToArrayAsync());
        var questions = JsonSerializer.Serialize(await db.GrammarExercises.AsNoTracking().OrderBy(row => row.Id).ToArrayAsync());
        var translations = JsonSerializer.Serialize(await db.GrammarExerciseTranslations.AsNoTracking().OrderBy(row => row.Id).ToArrayAsync());
        db.Users.Add(User.Create(7000, "completion@test.invalid", "Complete", "Test", null, Now));
        var ja = LearningProfile.Create(7001, 7000, "ja", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, Now);
        var de = LearningProfile.Create(7002, 7000, "de", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, Now);
        db.LearningProfiles.AddRange(ja, de);
        await db.SaveChangesAsync();
        await migrator.MigrateAsync();
        Check.That(JsonSerializer.Serialize(await db.VocabularyEntries.AsNoTracking().Where(row => row.Id < FirstTopic).OrderBy(row => row.Id).ToArrayAsync()) == entries &&
            JsonSerializer.Serialize(await db.GrammarExercises.AsNoTracking().Where(row => row.Id < FirstExercise).OrderBy(row => row.Id).ToArrayAsync()) == questions &&
            JsonSerializer.Serialize(await db.GrammarExerciseTranslations.AsNoTracking().Where(row => row.Id < FirstExercise).OrderBy(row => row.Id).ToArrayAsync()) == translations,
            "Upgrade preserves every old vocabulary/exercise/translation field.");
        var source = await db.GrammarExercises.AsNoTracking().FirstAsync(row => row.Id >= FirstExercise && row.Id < 1563703640122716160L);
        var point = await db.GrammarPoints.AsNoTracking().SingleAsync(row => row.Id == source.GrammarPointId);
        var language = await db.Languages.AsNoTracking().SingleAsync(row => row.Id == point.LanguageId);
        var localized = await db.GrammarExerciseTranslations.AsNoTracking().SingleAsync(row => row.GrammarExerciseId == source.Id && row.Locale == "vi");
        var selected = (await db.GrammarExercises.AsNoTracking().Where(row => row.GrammarPointId == point.Id).Take(5).ToArrayAsync());
        var localizedRows = await db.GrammarExerciseTranslations.AsNoTracking().Where(row => row.Locale == "vi" && selected.Select(item => item.Id).Contains(row.GrammarExerciseId)).ToArrayAsync();
        var snapshot = selected.Select((exercise, index) => GrammarPracticeQuestion.Create(90000 + index, exercise,
            localizedRows.Single(row => row.GrammarExerciseId == exercise.Id), point, language, [0, 1, 2, 3])).ToArray();
        db.GrammarPracticeSessions.Add(GrammarPracticeSession.Create(90010, ja, language, snapshot, Now, point));
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        async Task RejectRollback()
        {
            try { await migrator.MigrateAsync(Previous); }
            catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.ForeignKeyViolation)
            { Check.That(true, "Learning data blocks destructive content rollback."); return; }
            throw new InvalidOperationException("Expected a referenced-source rollback to fail.");
        }
        await RejectRollback();
        Check.That(await db.GrammarExercises.CountAsync() == 1000 && await db.LearningTopicItems.CountAsync() == 1000,
            "Failed Down restores the whole migration transaction.");
        await db.GrammarPracticeSessions.Where(row => row.Id == 90010).ExecuteDeleteAsync();
        var sense = await db.VocabularySenses.AsNoTracking().FirstAsync(row => row.Id >= FirstTopic && row.VocabularyEntryId < 1563703640143687680L);
        var word = await db.VocabularyEntries.AsNoTracking().SingleAsync(row => row.Id == sense.VocabularyEntryId);
        db.VocabularyLearningProgress.Add(VocabularyLearningProgress.Create(90020, ja, sense, word, language, Now));
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        await RejectRollback();
        await db.VocabularyLearningProgress.Where(row => row.Id == 90020).ExecuteDeleteAsync();
        await migrator.MigrateAsync(Previous);
        Check.That(await db.VocabularyEntries.CountAsync() == 770 && await db.GrammarExercises.CountAsync() == 300 &&
            await db.LearningTopics.CountAsync() == 6 && await db.LearningProfiles.CountAsync() == 2, "Down removes only completion content and keeps user profiles.");
        await migrator.MigrateAsync();
        await migrator.MigrateAsync();
        Check.That(await db.VocabularyEntries.CountAsync() == 1300 && await db.GrammarExercises.CountAsync() == 1000 &&
            await db.LearningTopics.CountAsync() == 14 && !db.Database.HasPendingModelChanges(), "Repeated Up is deterministic.");
        var catalog = await db.VocabularyEntries.AsNoTracking().ToDictionaryAsync(row => row.Id);
        var topics = await db.LearningTopics.AsNoTracking().ToDictionaryAsync(row => row.Id);
        foreach (var item in await db.LearningTopicItems.AsNoTracking().ToArrayAsync())
        {
            var entry = catalog[item.VocabularyEntryId];
            Check.That(entry.LanguageId == topics[item.LearningTopicId].LanguageId && item.Accepts(entry.Reading ?? entry.Term, entry) &&
                item.AcceptedAnswers.All(answer => item.Accepts(answer, entry)), "Every item uses the right-language source and accepts its declared readings.");
        }
        foreach (var group in (await db.GrammarExercises.AsNoTracking().ToArrayAsync()).GroupBy(row => row.GrammarPointId))
        {
            var grammar = await db.GrammarPoints.AsNoTracking().SingleAsync(row => row.Id == group.Key);
            var lang = await db.Languages.AsNoTracking().SingleAsync(row => row.Id == grammar.LanguageId);
            var profile = lang.Code == "ja" ? ja : de;
            var answers = await db.GrammarExerciseTranslations.AsNoTracking().Where(row => row.Locale == "vi" && group.Select(item => item.Id).Contains(row.GrammarExerciseId)).ToArrayAsync();
            var items = group.Select((exercise, index) => GrammarPracticeQuestion.Create(91000 + index, exercise,
                answers.Single(row => row.GrammarExerciseId == exercise.Id), grammar, lang, [3, 1, 0, 2])).ToArray();
            var session = GrammarPracticeSession.Create(92000, profile, lang, items, Now, grammar);
            foreach (var item in session.Items) session.Answer(item.Id, item.CorrectOptionIndex, Now);
            Check.That(session.Items.Count == 10 && session.Items.All(item => item.IsCorrect == true), "All 100 grammar points support complete ten-question grading.");
        }
    }

    public static async Task RunApiAsync(string database)
    {
        await using var app = TestApiHost.Build(database);
        await app.StartAsync();
        using var client = TestApiHost.Client(app);
        client.DefaultRequestHeaders.Authorization = new("Bearer", "learning-topics-test-a");
        async Task<T> Send<T>(string method, string path, object? body = null, int status = 200)
        {
            using var request = new HttpRequestMessage(new HttpMethod(method), path);
            if (body is not null) request.Content = JsonContent.Create(body);
            using var response = await client.SendAsync(request);
            if ((int)response.StatusCode != status) throw new InvalidOperationException($"{path}: {await response.Content.ReadAsStringAsync()}");
            Check.That(true, "Completion HTTP status.");
            return (await response.Content.ReadFromJsonAsync<T>(Json))!;
        }
        foreach (var (language, profile) in new[] { ("ja", 7001), ("de", 7002) })
        {
            var root = $"/api/v1/languages/{language}/learning-topics";
            var list = await Send<LearningTopicSummaryDto[]>("GET", root + "?locale=vi");
            Check.That(list.Select(row => row.Code).SequenceEqual(new[] { "numbers", "calendar", "clock-time", "money-and-prices", "age", "phone-numbers", "counting" }), "Discovery shows all seven topics.");
            foreach (var code in new[] { "money-and-prices", "age", "phone-numbers", "counting" })
            {
                var detail = await Send<LearningTopicDto>("GET", root + "/" + code + "?locale=vi");
                Check.That(detail.Rules.Count == 6 && detail.Rules.All(rule => !rule.IsTranslationFallback), "New topics expose six translated rules.");
                var reference = new List<LearningTopicItemDto>();
                string? cursor = null;
                do
                {
                    var page = await Send<LearningTopicItemPage>("GET", root + "/" + code + "/items?pageSize=37" +
                        (cursor is null ? "" : "&after=" + Uri.EscapeDataString(cursor)));
                    reference.AddRange(page.Items); cursor = page.NextCursor;
                } while (cursor is not null);
                var expected = code switch { "age" => 104, "counting" => 106, "phone-numbers" => 31, _ => language == "ja" ? 36 : 32 };
                Check.That(reference.Count == expected && reference.Select(item => item.Id).Distinct().Count() == expected, "All daily-life items paginate without missing or duplicate rows.");
                var practice = await Send<LearningTopicPracticeDto>("POST", root + "/" + code + "/practice", new { questionCount = 10 });
                var byId = reference.ToDictionary(item => item.Id);
                var result = await Send<LearningTopicPracticeResultDto>("POST", root + "/" + code + "/practice/check", new
                {
                    answers = practice.Items.Select(item => new LearningTopicAnswerInput(item.ItemId, byId[item.ItemId].Reading, item.Version, item.VocabularyVersion)).ToArray()
                });
                Check.That(result.CorrectCount == 10, "The existing practice flow works for every daily-life topic.");
                if (language == "ja" && code == "counting") Check.That(reference.Single(item => item.SortOrder == 9).Reading == "とお", "General-counter ten keeps its own reading instead of reusing cardinal じゅう.");
                if (language == "ja" && code == "age") Check.That(reference.Single(item => item.SortOrder == 20).Reading == "はたち" && reference.Single(item => item.SortOrder == 8).Reading == "はっさい", "Age irregularities are present.");
                if (language == "de" && code == "age") Check.That(reference.Single(item => item.SortOrder == 1).Reading == "ein Jahr alt", "Age one has the singular German year form.");
            }
            var grammarRoot = $"/api/v1/learning-profiles/{profile}/grammar-practice";
            var options = await Send<GrammarPracticeOptionsDto>("GET", grammarRoot + "/options");
            Check.That(options.AvailableQuestionCount == 500 && options.GrammarPoints.Count == 50 && options.GrammarPoints.All(row => row.AvailableQuestionCount == 10),
                "Both languages expose all fifty grammar points and five hundred eligible questions.");
            foreach (var point in options.GrammarPoints)
            {
                var session = await Send<GrammarPracticeSessionDto>("POST", grammarRoot + "/sessions", new { grammarPointCode = point.Code, questionCount = 10 }, 201);
                Check.That(session.Items.Count == 10 && session.Items.All(item => item.GrammarPointId == session.Session.GrammarPointId), "Every grammar point can issue a complete HTTP practice session.");
                await Send<GrammarPracticeSessionDto>("POST", grammarRoot + "/sessions/" + session.Session.Id + "/abandon", new { version = session.Session.Version });
            }
        }
        await app.StopAsync();
    }
}
