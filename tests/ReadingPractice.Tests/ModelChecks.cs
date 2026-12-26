using Domain.LearningProgress;
using Domain.Reading;
using Domain.ReadingPractice;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace ReadingPractice.Tests;

internal static class ModelChecks
{
    internal const string MigrationSuffix = "_AddReadingPracticeAndProgress";
    internal static ApplicationDbContext Context(string database) => new(new DbContextOptionsBuilder<ApplicationDbContext>()
        .UseNpgsql(database, provider => provider.MigrationsHistoryTable("__ef_migrations_history")).Options);

    internal static void Run()
    {
        using var db = Context("Host=localhost;Database=unused;Username=unused");
        var model = db.GetService<IDesignTimeModel>().Model;
        foreach (var type in new[] { typeof(ReadingPracticeSession), typeof(ReadingPracticeSessionItem), typeof(ReadingPassageProgress) })
        {
            var entity = model.FindEntityType(type)!;
            Check.That(entity.FindProperty("Id")!.ValueGenerated == ValueGenerated.Never && entity.FindProperty("Version")!.IsConcurrencyToken &&
                entity.GetProperties().All(property => !property.IsShadowProperty()), "Explicit Snowflake IDs, version tokens and FK columns follow conventions.");
            Check.That(!entity.GetSeedData().Any(), "No learner sessions or progress are seeded.");
            foreach (var timestamp in entity.GetProperties().Where(property => property.ClrType == typeof(DateTimeOffset) || property.ClrType == typeof(DateTimeOffset?)))
                Check.That(timestamp.GetColumnType() == "timestamp with time zone", "Timestamps are timestamptz.");
        }
        var root = model.FindEntityType(typeof(ReadingPracticeSession))!;
        Check.That(root.FindProperty("Status")!.GetTypeMapping().Converter!.ProviderClrType == typeof(string), "Status persists as enum names.");
        Check.That(root.GetIndexes().Any(index => index.IsUnique && index.Properties.Select(property => property.Name).SequenceEqual(new[] { "LearningProfileId", "RequestId" })), "Creation retries are unique within the profile.");
        Check.That(root.GetIndexes().All(index => index.Properties.Count != 1 || index.Properties[0].Name != "LearningProfileId"), "Composite indexes cover profile lookups.");
        var progress = model.FindEntityType(typeof(ReadingPassageProgress))!;
        Check.That(progress.GetIndexes().Any(index => index.IsUnique && index.Properties.Select(property => property.Name).SequenceEqual(new[] { "LearningProfileId", "TargetLanguage", "ReadingPassageId" })), "One progress row per profile/passage is enforced.");
        var item = model.FindEntityType(typeof(ReadingPracticeSessionItem))!;
        Check.That(item.FindProperty("IsCorrect") is null && root.FindProperty("AnsweredCount") is null && root.FindProperty("CorrectCount") is null && progress.FindProperty("IncorrectAnswerCount") is null,
            "Derived counts and correctness have no redundant columns.");
        Check.That(item.GetForeignKeys().Any(key => key.Properties.Select(property => property.Name).SequenceEqual(new[] { "SessionId", "ReadingPassageId" })) &&
            item.GetForeignKeys().Any(key => key.Properties.Select(property => property.Name).SequenceEqual(new[] { "ReadingQuestionId", "ReadingPassageId" })), "Composite FKs prevent cross-passage item insertion.");
        foreach (var type in new[] { typeof(ReadingPracticeSession), typeof(ReadingPassageProgress) })
        {
            var entity = model.FindEntityType(type)!;
            Check.That(entity.GetForeignKeys().Any(key => key.Properties.Select(property => property.Name).SequenceEqual(new[] { "LearningProfileId", "TargetLanguage" }) && key.DeleteBehavior == DeleteBehavior.Cascade) &&
                entity.GetForeignKeys().Any(key => key.Properties.Select(property => property.Name).SequenceEqual(new[] { "ReadingPassageId", "LanguageId" }) && key.DeleteBehavior == DeleteBehavior.Restrict), "Ownership and source language use database-enforced composite keys.");
        }
        Check.That(model.FindEntityType(typeof(ReadingPassage))!.GetKeys().Any(key => key.Properties.Select(property => property.Name).SequenceEqual(new[] { "Id", "LanguageId" })) &&
            model.FindEntityType(typeof(ReadingQuestion))!.GetKeys().Any(key => key.Properties.Select(property => property.Name).SequenceEqual(new[] { "Id", "ReadingPassageId" })), "Principal catalog keys preserve language and passage scopes.");
        var assembly = db.GetService<IMigrationsAssembly>();
        var migration = assembly.CreateMigration(assembly.Migrations.Single(row => row.Key.EndsWith(MigrationSuffix, StringComparison.Ordinal)).Value, db.Database.ProviderName!);
        Check.That(migration.UpOperations.All(operation => operation is CreateTableOperation or CreateIndexOperation or AddUniqueConstraintOperation), "Migration adds only module tables/indexes and two required source keys.");
        Check.That(migration.UpOperations.OfType<CreateTableOperation>().Select(table => table.Name).Order().SequenceEqual(new[] { "reading_passage_progress", "reading_practice_session_items", "reading_practice_sessions" }), "Exactly three tables are added.");
        Check.That(migration.UpOperations.OfType<AddUniqueConstraintOperation>().Count() == 2, "Only two source alternate keys are added.");
        Check.That(!db.Database.HasPendingModelChanges(), "Model and migration snapshot agree.");
    }
}
