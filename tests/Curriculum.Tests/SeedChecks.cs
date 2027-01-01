using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Curriculum.Models;
using Domain.Curriculum;
using Domain.Languages;
using Domain.LearningTopics;
using Domain.Reading;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Npgsql;

namespace Curriculum.Tests;

internal static class SeedChecks
{
    private const string Structure = "20261220102515_AddLearningCurriculum";
    private const string Seed = "20261231032221_SeedIntroductoryCurriculum";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };

    internal static void Run()
    {
        using var db = ModelChecks.Context("Host=localhost;Database=unused;Username=unused");
        var model = db.GetService<IDesignTimeModel>().Model;
        IDictionary<string, object?>[] Rows<T>() => model.FindEntityType(typeof(T))!.GetSeedData().ToArray();
        var courses = Rows<LearningCourse>(); var units = Rows<LearningUnit>(); var lessons = Rows<LearningLesson>();
        var activities = Rows<LearningLessonActivity>();
        var languages = Rows<Language>().ToDictionary(row => (long)row["Id"]!, row => (string)row["Code"]!);
        Check.That(courses.Length == 2 && units.Length == 16 && lessons.Length == 49 && activities.Length == 337,
            "The authored curriculum contains two courses, sixteen units, forty-nine lessons and 337 activities.");
        foreach (var course in courses)
        {
            var languageId = (long)course["LanguageId"]!;
            var language = languages[languageId];
            Check.That((string)course["Code"]! == "intro" && units.Count(row => Equals(row["LearningCourseId"], course["Id"])) == 8 &&
                lessons.Count(row => Equals(row["LanguageId"], languageId)) == (language == "ja" ? 25 : 24), "Each language has its own complete introductory route.");
            var steps = activities.Where(row => Equals(row["LanguageId"], languageId)).ToArray();
            Check.That(steps.Select(row => (LearningActivityKind)row["Kind"]!).Distinct().Order().SequenceEqual(Enum.GetValues<LearningActivityKind>()),
                "Each route includes all twelve supported activity kinds.");
            var topicIds = Rows<LearningTopic>().Where(row => Equals(row["LanguageId"], languageId)).Select(row => row["Id"]).ToHashSet();
            foreach (var kind in new[] { LearningActivityKind.LearningTopicStudy, LearningActivityKind.LearningTopicPractice, LearningActivityKind.ListeningPractice })
                Check.That(topicIds.SetEquals(steps.Where(row => Equals(row["Kind"], kind)).Select(row => row["LearningTopicId"])), "Every basic topic is studied and practised, including listening.");
            var readingIds = Rows<ReadingPassage>().Where(row => Equals(row["LanguageId"], languageId)).Select(row => row["Id"]).ToHashSet();
            foreach (var kind in new[] { LearningActivityKind.ReadingStudy, LearningActivityKind.ReadingPractice })
                Check.That(readingIds.SetEquals(steps.Where(row => Equals(row["Kind"], kind)).Select(row => row["ReadingPassageId"])), "All ten existing reading passages have study and comprehension activities.");
        }
        foreach (var unit in units)
            Check.That(lessons.Any(row => Equals(row["LearningUnitId"], unit["Id"])), "No published seeded unit is empty.");
        foreach (var lesson in lessons)
        {
            var steps = activities.Where(row => Equals(row["LearningLessonId"], lesson["Id"])).OrderBy(row => row["SortOrder"]).ToArray();
            Check.That(steps.Length is > 0 and <= 20 && steps.Select(row => row["SortOrder"]).Distinct().Count() == steps.Length,
                "Each lesson has a bounded, unambiguous sequence of activities.");
            foreach (var step in steps.Where(row => row["Kind"] is LearningActivityKind.GrammarPractice or LearningActivityKind.ReadingPractice or LearningActivityKind.LearningTopicPractice or LearningActivityKind.ListeningPractice))
            {
                var kind = (LearningActivityKind)step["Kind"]!;
                var study = kind == LearningActivityKind.GrammarPractice ? LearningActivityKind.GrammarStudy :
                    kind == LearningActivityKind.ReadingPractice ? LearningActivityKind.ReadingStudy : LearningActivityKind.LearningTopicStudy;
                var reference = kind == LearningActivityKind.GrammarPractice ? "GrammarPointId" : kind == LearningActivityKind.ReadingPractice ? "ReadingPassageId" : "LearningTopicId";
                Check.That(steps.Any(row => Equals(row["Kind"], study) && Equals(row[reference], step[reference]) && (int)row["SortOrder"]! < (int)step["SortOrder"]!),
                    "Source study precedes practice of the same material within a lesson.");
            }
        }
        foreach (var (parents, texts, parentKey, marker, body) in new[]
        {
            (courses, Rows<LearningCourseTranslation>(), "LearningCourseId", "CourseVersion", "Description"),
            (units, Rows<LearningUnitTranslation>(), "LearningUnitId", "UnitVersion", "Description"),
            (lessons, Rows<LearningLessonTranslation>(), "LearningLessonId", "LessonVersion", "Objective")
        })
        foreach (var parent in parents)
        {
            var localized = texts.Where(row => Equals(row[parentKey], parent["Id"])).ToArray();
            Check.That(localized.Select(row => (string)row["Locale"]!).Order().SequenceEqual(new[] { "en", "vi" }) &&
                localized.All(row => Equals(row[marker], parent["Version"]) && !string.IsNullOrWhiteSpace((string)row[body]!) &&
                    !string.IsNullOrWhiteSpace((string)row["Title"]!)), "Every course, unit and lesson has complete current vi/en text.");
        }
        var allIds = model.GetEntityTypes().SelectMany(entity => entity.GetSeedData()).Select(row => (long)row["Id"]!).ToArray();
        Check.That(allIds.Distinct().Count() == allIds.Length && allIds.All(id => ((id >> 12) & 1023) == 1023), "Curriculum Snowflake IDs do not collide with any existing module seed.");
        var migrations = db.GetService<IMigrationsAssembly>();
        var migration = migrations.CreateMigration(migrations.Migrations.Single(row => row.Key.EndsWith("_SeedIntroductoryCurriculum", StringComparison.Ordinal)).Value, db.Database.ProviderName!);
        Check.That(migration.UpOperations.All(operation => operation is InsertDataOperation) && migration.UpOperations.OfType<InsertDataOperation>()
            .Select(row => row.Table).Distinct().Count() == 7, "The seed migration only inserts into the seven curriculum tables.");
    }

    internal static async Task RunDatabaseAsync(string database)
    {
        await using var db = ModelChecks.Context(database);
        var migrator = db.GetService<IMigrator>();
        var now = new TestClock().GetUtcNow();
        var ja = await db.Languages.AsNoTracking().SingleAsync(row => row.Code == "ja");
        var before = await Fingerprint(database, includeCurriculum: false);
        // A pre-existing authored natural key must fail atomically instead of being overwritten.
        db.LearningCourses.Add(LearningCourse.Create(9600000, ja.Id, "intro", "Existing", "Authored course", false, 0, now));
        await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        try { await migrator.MigrateAsync(Seed); throw new InvalidOperationException("Expected conflicting authored code to block seed."); }
        catch (PostgresException error) when (error.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            Check.That(await db.LearningCourses.CountAsync() == 1 && !await db.LearningUnits.AnyAsync() && !await db.LearningLessons.AnyAsync(),
                "A seed key conflict aborts all inserts atomically and preserves the authored course.");
        }
        await db.LearningCourses.Where(row => row.Id == 9600000).ExecuteDeleteAsync();
        await migrator.MigrateAsync(Seed);
        Check.That(before == await Fingerprint(database, includeCurriculum: false), "Seed Up preserves all original source, audio and learner data.");
        var seeded = await Fingerprint(database);
        await migrator.MigrateAsync(Seed);
        Check.That(seeded == await Fingerprint(database), "Running database update again does not duplicate or revise seed rows.");
        await VerifyApi(database);
        Check.That(seeded == await Fingerprint(database), "Seeded curriculum discovery and temporary audio-readiness checks preserve the database.");

        var course = await db.LearningCourses.AsNoTracking().SingleAsync(row => row.LanguageId == ja.Id);
        var unit = await db.LearningUnits.AsNoTracking().FirstAsync(row => row.LearningCourseId == course.Id);
        var lesson = await db.LearningLessons.AsNoTracking().FirstAsync(row => row.LearningUnitId == unit.Id);
        async Task Guard()
        {
            var fingerprint = await Fingerprint(database);
            try { await migrator.MigrateAsync(Structure); throw new InvalidOperationException("Expected protected seed rollback."); }
            catch (PostgresException error) when (error.SqlState == PostgresErrorCodes.RaiseException)
            { Check.That(fingerprint == await Fingerprint(database), "Protected Down refuses changed/extended seed without a partial deletion or history change."); }
        }
        await using var connection = new NpgsqlConnection(database); await connection.OpenAsync();
        async Task Execute(string sql)
        { await using var command = new NpgsqlCommand(sql, connection); await command.ExecuteNonQueryAsync(); }
        foreach (var type in ModelChecks.Types)
        {
            var entity = db.GetService<IDesignTimeModel>().Model.FindEntityType(type)!;
            var id = (long)entity.GetSeedData().First()["Id"]!;
            // Deliberately bypass version updates to prove content comparison is not just a version check.
            var column = type == typeof(LearningLessonActivity) ? "sort_order" : type.Name.EndsWith("Translation", StringComparison.Ordinal) ? "title" : "native_title";
            var expression = column == "sort_order" ? "sort_order + 100" : column + " || ' changed'";
            await Execute($"UPDATE {entity.GetTableName()} SET {column} = {expression} WHERE id = {id}");
            await Guard();
            var restore = column == "sort_order" ? "sort_order - 100" : $"left({column}, length({column}) - 8)";
            await Execute($"UPDATE {entity.GetTableName()} SET {column} = {restore} WHERE id = {id}");
        }
        var passage = await db.ReadingPassages.AsNoTracking().FirstAsync(row => row.LanguageId == ja.Id);
        object[] additions =
        [
            LearningUnit.Create(9600010, course, "authored", "Authored", "Added unit", false, 0, now),
            LearningLesson.Create(9600011, unit, "authored", "Authored", "Added lesson", false, 0, now),
            LearningLessonActivity.Create(9600012, lesson, "authored", LearningActivitySource.ForReading(passage, LearningActivityKind.ReadingStudy), false, 0, now),
            LearningCourseTranslation.Create(9600013, course, "fr", "Ajout", "Texte ajouté", now),
            LearningUnitTranslation.Create(9600014, unit, "fr", "Ajout", "Texte ajouté", now),
            LearningLessonTranslation.Create(9600015, lesson, "fr", "Ajout", "Objectif ajouté", now)
        ];
        foreach (var addition in additions)
        {
            db.Add(addition); await db.SaveChangesAsync(); db.ChangeTracker.Clear();
            await Guard();
            db.Remove(addition); await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        }
        // Also protect an authored descendant nested underneath an authored unit on a seeded root.
        var extraUnit = (LearningUnit)additions[0];
        var extraLesson = LearningLesson.Create(9600016, extraUnit, "nested", "Nested", "Nested objective", false, 0, now);
        db.AddRange(extraUnit, extraLesson); await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        await Guard();
        await db.LearningUnits.Where(row => row.Id == extraUnit.Id).ExecuteDeleteAsync();
        var missing = await db.LearningLessonActivities.AsNoTracking().FirstAsync();
        await db.LearningLessonActivities.Where(row => row.Id == missing.Id).ExecuteDeleteAsync(); await Guard();
        db.Add(missing); await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        Check.That(seeded == await Fingerprint(database), "Guard checks restore the exact original seed.");
        var unrelated = LearningCourse.Create(9600020, ja.Id, "independent", "Independent", "Authored elsewhere", false, 0, now);
        db.Add(unrelated); await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        await migrator.MigrateAsync(Structure);
        Check.That(await db.LearningCourses.CountAsync() == 1 && await db.LearningCourses.AnyAsync(row => row.Id == unrelated.Id) &&
            !await db.LearningUnits.AnyAsync() && !await db.LearningLessonActivities.AnyAsync() && before == await Fingerprint(database, false),
            "Safe Down removes only untouched seed and leaves independently authored courses and every earlier table intact.");
        await db.LearningCourses.Where(row => row.Id == unrelated.Id).ExecuteDeleteAsync();
        await migrator.MigrateAsync(Seed);
        Check.That(seeded == await Fingerprint(database), "Down then Up reproduces exactly the same seed, IDs, text, bindings and timestamps.");
        // Leave the schema-only fixture for the independent API contract tests.
        await migrator.MigrateAsync(Structure);
    }

    private static async Task VerifyApi(string database)
    {
        await using var app = TestApiHost.Build(database);
        await app.StartAsync();
        using var client = TestApiHost.Client(app);
        client.DefaultRequestHeaders.Authorization = new("Bearer", "curriculum-test-a");
        async Task<T> Get<T>(string route)
        {
            using var response = await client.GetAsync(route);
            var body = await response.Content.ReadAsStringAsync();
            Check.That(response.IsSuccessStatusCode, $"Seeded API route {route} is reachable: {body}");
            return JsonSerializer.Deserialize<T>(body, Json)!;
        }
        var listening = new List<string>();
        foreach (var language in new[] { "ja", "de" })
        foreach (var locale in new[] { "vi", "en" })
        {
            var root = $"/api/v1/languages/{language}/learning-courses";
            var courses = await Get<CurriculumPage<LearningCourseSummaryDto>>(root + $"?locale={locale}");
            Check.That(courses.Items.Count == 1 && courses.Items[0].Code == "intro" && courses.Items[0].TranslationLocale == locale,
                "Course discovery exposes the seeded intro course in the requested locale.");
            var units = await Get<CurriculumPage<LearningUnitSummaryDto>>(root + $"/intro/units?locale={locale}");
            Check.That(units.Items.Count == 8 && units.Items.All(row => row.TranslationLocale == locale && !row.IsTranslationFallback), "All eight units are translated and discoverable.");
            var lessonCount = 0; var activityCount = 0;
            foreach (var unit in units.Items)
            {
                var path = root + $"/intro/units/{unit.Code}/lessons";
                var lessons = await Get<CurriculumPage<LearningLessonSummaryDto>>(path + $"?locale={locale}");
                lessonCount += lessons.Items.Count;
                Check.That(lessons.Items.Count > 0 && lessons.Items.All(row => row.TranslationLocale == locale && !row.IsTranslationFallback), "Each unit returns its current translated lessons.");
                foreach (var lesson in lessons.Items)
                {
                    string? cursor = null;
                    do
                    {
                        var page = await Get<CurriculumPage<LearningLessonActivityDto>>(path + $"/{lesson.Code}/activities?locale={locale}&pageSize=5" +
                            (cursor is null ? "" : "&after=" + Uri.EscapeDataString(cursor)));
                        activityCount += page.Items.Count;
                        foreach (var activity in page.Items)
                        {
                            Check.That(activity.Kind == LearningActivityKind.HandwritingPractice
                                    ? activity.Source is { TranslationLocale: null, RelatedCode: not null, TemplateId: not null } && activity.Source.Title == activity.Source.NativeTitle
                                    : activity.Source is { TranslationLocale: not null, IsTranslationFallback: false } && activity.Source.TranslationLocale == locale,
                                $"Seed binding {language}/{unit.Code}/{lesson.Code}/{activity.Code} resolves its localized source or untranslated character symbol.");
                            if (activity.Kind == LearningActivityKind.ListeningPractice)
                            {
                                Check.That(!activity.IsAvailable && activity.AvailableQuestionCount == 0 && activity.UnavailableReason == LearningActivityUnavailableReason.InsufficientQuestions,
                                    "A database-only install accurately marks listening unavailable until audio initialization.");
                                if (locale == "vi") listening.Add(path + $"/{lesson.Code}/activities/{activity.Code}?locale=vi");
                            }
                            else Check.That(activity.IsAvailable, $"Seeded practice/study is ready: {language}/{lesson.Code}/{activity.Code}: {activity.UnavailableReason}");
                        }
                        cursor = page.NextCursor;
                    } while (cursor is not null);
                }
            }
            Check.That(lessonCount == (language == "ja" ? 25 : 24) && activityCount == (language == "ja" ? 166 : 171), "Pagination exposes every seeded lesson and activity exactly within its language.");
        }
        await using var db = ModelChecks.Context(database);
        var entryIds = await db.LearningTopicItems.Select(row => row.VocabularyEntryId).Distinct().ToArrayAsync();
        var audio = await db.VocabularyEntries.AsNoTracking().Where(row => entryIds.Contains(row.Id)).Select(row => new { row.Id, row.AudioUrl }).ToArrayAsync();
        // Local test-only URLs exercise readiness. No storage or external HTTP is called.
        await db.VocabularyEntries.Where(row => entryIds.Contains(row.Id)).ExecuteUpdateAsync(set => set.SetProperty(row => row.AudioUrl, row => "https://audio.test.invalid/" + row.Id + ".mp3"));
        foreach (var route in listening)
        {
            var ready = await Get<LearningLessonActivityDto>(route);
            Check.That(ready.IsAvailable && ready.AvailableQuestionCount >= 5, "Every seeded listening topic becomes available when its audio is initialized.");
        }
        foreach (var group in audio.GroupBy(row => row.AudioUrl))
        {
            var ids = group.Select(row => row.Id).ToArray();
            await db.VocabularyEntries.Where(row => ids.Contains(row.Id)).ExecuteUpdateAsync(set => set.SetProperty(row => row.AudioUrl, group.Key));
        }
        await app.StopAsync();
    }

    private static async Task<string> Fingerprint(string database, bool includeCurriculum = true)
    {
        await using var connection = new NpgsqlConnection(database); await connection.OpenAsync();
        var tables = new List<string>();
        await using (var command = new NpgsqlCommand("SELECT tablename FROM pg_tables WHERE schemaname='public' AND tablename <> '__ef_migrations_history' ORDER BY tablename", connection))
        await using (var reader = await command.ExecuteReaderAsync())
            while (await reader.ReadAsync())
                if (includeCurriculum || (!reader.GetString(0).StartsWith("learning_course", StringComparison.Ordinal) && !reader.GetString(0).StartsWith("learning_unit", StringComparison.Ordinal) && !reader.GetString(0).StartsWith("learning_lesson", StringComparison.Ordinal)))
                    tables.Add(reader.GetString(0));
        if (includeCurriculum) tables.Add("__ef_migrations_history");
        var hashes = new List<string>(); using var identifiers = new NpgsqlCommandBuilder();
        foreach (var table in tables)
        {
            await using var command = new NpgsqlCommand($"SELECT md5(COALESCE(jsonb_agg(to_jsonb(t) ORDER BY to_jsonb(t)::text)::text,'')) FROM {identifiers.QuoteIdentifier(table)} AS t", connection);
            hashes.Add(table + "=" + (string)(await command.ExecuteScalarAsync())!);
        }
        return string.Join('|', hashes);
    }
}
