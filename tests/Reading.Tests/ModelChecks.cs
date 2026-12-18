using System.Text.Json;
using Domain.Reading;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace Reading.Tests;

internal static class ModelChecks
{
    internal static ApplicationDbContext Context(string database) => new(new DbContextOptionsBuilder<ApplicationDbContext>()
        .UseNpgsql(database, provider => provider.MigrationsHistoryTable("__ef_migrations_history")).Options);

    internal static void Run()
    {
        using var db = Context("Host=localhost;Database=unused;Username=unused");
        var model = db.GetService<IDesignTimeModel>().Model;
        var names = new[] { typeof(ReadingPassage), typeof(ReadingPassageTranslation), typeof(ReadingQuestion), typeof(ReadingQuestionTranslation) };
        foreach (var type in names)
        {
            var entity = model.FindEntityType(type)!;
            Check.That(entity.FindProperty("Id")!.ValueGenerated == ValueGenerated.Never && entity.FindProperty("Version")!.IsConcurrencyToken &&
                entity.GetProperties().All(property => !property.IsShadowProperty()), "Explicit Snowflake keys and optimistic concurrency follow the content conventions.");
            Check.That(entity.GetForeignKeys().All(key => key.DeleteBehavior == DeleteBehavior.Cascade), "Catalog children follow the existing cascade ownership convention.");
            foreach (var timestamp in entity.GetProperties().Where(property => property.ClrType == typeof(DateTimeOffset)))
                Check.That(timestamp.GetColumnType() == "timestamp with time zone", "All content timestamps use timestamptz.");
        }
        var passages = model.FindEntityType(typeof(ReadingPassage))!.GetSeedData().ToArray();
        var passageTranslations = model.FindEntityType(typeof(ReadingPassageTranslation))!.GetSeedData().ToArray();
        var questions = model.FindEntityType(typeof(ReadingQuestion))!.GetSeedData().ToArray();
        var questionTranslations = model.FindEntityType(typeof(ReadingQuestionTranslation))!.GetSeedData().ToArray();
        Check.That(passages.Length == 20 && passageTranslations.Length == 40 && questions.Length == 100 && questionTranslations.Length == 200,
            "Seed contains twenty passages, five questions per passage, and complete Vietnamese/English translations.");
        var languages = model.GetEntityTypes().Single(entity => entity.ClrType.Name == "Language").GetSeedData().ToDictionary(row => (long)row["Id"]!, row => (string)row["Code"]!);
        foreach (var language in new[] { "ja", "de" })
        {
            var bundle = passages.Where(row => languages[(long)row["LanguageId"]!] == language).ToArray();
            Check.That(bundle.Length == 10 && bundle.Select(row => ((string)row["Code"]!).Split('-')[0]).Distinct().Count() == 5,
                "Each language covers two passages for each of five everyday themes.");
        }
        foreach (var passage in passages)
        {
            var id = (long)passage["Id"]!;
            Check.That((bool)passage["IsPublished"]! && (long)passage["Version"]! == 1 && ((string)passage["Body"]!).Length >= 70,
                "Each passage is complete, published and revisioned.");
            Check.That(passageTranslations.Where(row => (long)row["ReadingPassageId"]! == id).Select(row => (string)row["Locale"]!).Order()
                .SequenceEqual(new[] { "en", "vi" }), "Every passage has exactly the two supported explanation locales.");
            Check.That(questions.Count(row => (long)row["ReadingPassageId"]! == id) == 5, "Every passage has five question rows.");
        }
        foreach (var question in questions)
        {
            var id = (long)question["Id"]!;
            var options = (string[])question["Options"]!;
            Check.That(options.Length == 4 && options.Distinct(StringComparer.Ordinal).Count() == 4 &&
                (int)question["CorrectOptionIndex"]! is >= 0 and < 4 && (long)question["PassageVersion"]! == 1,
                "Canonical choices and source revision are well formed.");
            var localized = questionTranslations.Where(row => (long)row["ReadingQuestionId"]! == id).ToArray();
            Check.That(localized.Select(row => (string)row["Locale"]!).Order().SequenceEqual(new[] { "en", "vi" }) &&
                localized.All(row => (long)row["QuestionVersion"]! == 1 && ((string[])row["Options"]!).Length == options.Length && !string.IsNullOrWhiteSpace((string)row["Explanation"]!)),
                "Localized questions preserve source revision and option arity with explanations.");
        }
        Check.That(questions.Select(row => (int)row["CorrectOptionIndex"]!).Distinct().Order().SequenceEqual(new[] { 0, 1, 2, 3 }), "Correct answer positions vary while remaining deterministic.");
        var allIds = model.GetEntityTypes().SelectMany(entity => entity.GetSeedData()).Select(row => (long)row["Id"]!).ToArray();
        Check.That(allIds.Length == allIds.Distinct().Count() && allIds.All(id => ((id >> 12) & 1023) == 1023), "Reading allocations stay within reserved Snowflake generator 1023 and do not collide with prior content.");
        var passageType = model.FindEntityType(typeof(ReadingPassage))!;
        var questionType = model.FindEntityType(typeof(ReadingQuestion))!;
        Check.That(passageType.GetIndexes().All(index => index.Properties.Count != 1 || index.Properties[0].Name != "LanguageId") &&
            questionType.GetIndexes().All(index => index.Properties.Count != 1 || index.Properties[0].Name != "ReadingPassageId"), "Unique/order indexes already cover parent lookup prefixes.");
        using var stream = typeof(ApplicationDbContext).Assembly.GetManifestResourceStream("Reading.passages.json")!;
        using var json = JsonDocument.Parse(stream);
        foreach (var passage in json.RootElement.EnumerateArray())
        {
            var code = passage.GetProperty("code").GetString()!;
            var language = passage.GetProperty("languageCode").GetString()!;
            var entity = passages.Single(row => (string)row["Code"]! == code && languages[(long)row["LanguageId"]!] == language);
            foreach (var sourceQuestion in passage.GetProperty("questions").EnumerateArray())
            {
                Check.That(passage.GetProperty("body").GetString()!.Contains(sourceQuestion.GetProperty("evidence").GetString()!, StringComparison.Ordinal),
                    "Authored seed questions carry a literal supporting sentence/snippet in the source passage.");
                var key = sourceQuestion.GetProperty("code").GetString()!;
                var question = questions.Single(row => (long)row["ReadingPassageId"]! == (long)entity["Id"]! && (string)row["Code"]! == key);
                var answer = (int)question["CorrectOptionIndex"]!;
                foreach (var translation in sourceQuestion.GetProperty("translations").EnumerateObject())
                {
                    var row = questionTranslations.Single(row => (long)row["ReadingQuestionId"]! == (long)question["Id"]! && (string)row["Locale"]! == translation.Name);
                    Check.That(((string[])row["Options"]!)[answer] == translation.Value.GetProperty("options")[answer].GetString(),
                        "Translation option order is preserved in mapped seed rows.");
                }
            }
        }
        var assembly = db.GetService<IMigrationsAssembly>();
        var migration = assembly.CreateMigration(assembly.Migrations.Single(row => row.Key.EndsWith("_AddReadingCatalog", StringComparison.Ordinal)).Value, db.Database.ProviderName!);
        Check.That(migration.UpOperations.All(operation => operation is CreateTableOperation or CreateIndexOperation or InsertDataOperation) &&
            migration.UpOperations.OfType<CreateTableOperation>().Count() == 4 && migration.UpOperations.OfType<InsertDataOperation>().Sum(operation => operation.Values.GetLength(0)) == 360,
            "Migration creates four content tables and inserts precisely its 360 content rows.");
        Check.That(!db.Database.HasPendingModelChanges(), "Reading model and generated snapshot agree.");
    }
}
