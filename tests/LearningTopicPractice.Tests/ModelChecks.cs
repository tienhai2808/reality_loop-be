using Domain.LearningProgress;
using Domain.LearningTopicPractice;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace LearningTopicPractice.Tests;

internal static class ModelChecks
{
    internal const string MigrationSuffix = "_AddLearningTopicPracticeAndProgress";
    internal static ApplicationDbContext Context(string database) => new(new DbContextOptionsBuilder<ApplicationDbContext>()
        .UseNpgsql(database, provider => provider.MigrationsHistoryTable("__ef_migrations_history")).Options);

    internal static void Run()
    {
        using var db = Context("Host=localhost;Database=unused;Username=unused");
        var model = db.GetService<IDesignTimeModel>().Model;
        foreach (var type in new[] { typeof(LearningTopicPracticeSession), typeof(LearningTopicPracticeSessionItem), typeof(LearningTopicProgress) })
        {
            var entity = model.FindEntityType(type)!;
            Check.That(entity.FindProperty("Id")!.ValueGenerated == ValueGenerated.Never && entity.FindProperty("Version")!.IsConcurrencyToken &&
                !entity.GetProperties().Any(property => property.IsShadowProperty()), "Mappings retain Snowflake IDs, concurrency tokens and explicit FK properties.");
            Check.That(!entity.GetSeedData().Any(), "No personal sessions, answers or progress are seeded.");
            foreach (var property in entity.GetProperties().Where(property => property.ClrType == typeof(DateTimeOffset) || property.ClrType == typeof(DateTimeOffset?)))
                Check.That(property.GetColumnType() == "timestamp with time zone", "All event timestamps persist as timestamptz.");
        }
        var root = model.FindEntityType(typeof(LearningTopicPracticeSession))!;
        Check.That(root.FindProperty("Status")!.GetTypeMapping().Converter!.ProviderClrType == typeof(string), "Session enum names persist as strings.");
        Check.That(root.GetIndexes().Any(index => index.IsUnique && index.Properties.Select(property => property.Name).SequenceEqual(new[] { "LearningProfileId", "RequestId" })),
            "Creation receipts are unique within a profile.");
        Check.That(root.GetIndexes().All(index => index.Properties.Count != 1 || index.Properties[0].Name != "LearningProfileId"), "History and receipt indexes cover profile lookup without an extra profile index.");
        var progress = model.FindEntityType(typeof(LearningTopicProgress))!;
        Check.That(progress.GetIndexes().Any(index => index.IsUnique && index.Properties.Select(property => property.Name).SequenceEqual(new[] { "LearningProfileId", "TargetLanguage", "LearningTopicId" })),
            "Progress is unique per language-validated profile/topic scope.");
        var item = model.FindEntityType(typeof(LearningTopicPracticeSessionItem))!;
        Check.That(item.FindProperty("IsCorrect") is null && root.FindProperty("CorrectCount") is null && progress.FindProperty("IncorrectAnswerCount") is null,
            "Derived values are not duplicated in DB columns.");
        Check.That(item.GetForeignKeys().Any(fk => fk.Properties.Select(property => property.Name).SequenceEqual(new[] { "SessionId", "LearningTopicId", "LanguageId" })) &&
            item.GetForeignKeys().Any(fk => fk.Properties.Select(property => property.Name).SequenceEqual(new[] { "LearningTopicItemId", "LearningTopicId", "VocabularyEntryId" })) &&
            item.GetForeignKeys().Any(fk => fk.Properties.Select(property => property.Name).SequenceEqual(new[] { "VocabularyEntryId", "LanguageId" })),
            "Composite FKs protect the complete session/topic/vocabulary language graph.");
        var assembly = db.GetService<IMigrationsAssembly>();
        var migration = assembly.CreateMigration(assembly.Migrations.Single(entry => entry.Key.EndsWith(MigrationSuffix, StringComparison.Ordinal)).Value, db.Database.ProviderName!);
        Check.That(migration.UpOperations.All(operation => operation is CreateTableOperation or CreateIndexOperation or AddUniqueConstraintOperation),
            "Migration only adds the module tables, indexes and ownership keys.");
        Check.That(migration.UpOperations.OfType<CreateTableOperation>().Select(table => table.Name).Order()
            .SequenceEqual(new[] { "learning_topic_practice_session_items", "learning_topic_practice_sessions", "learning_topic_progress" }), "Exactly three module tables are added.");
        Check.That(!db.Database.HasPendingModelChanges(), "The EF model agrees with its migration snapshot.");
    }
}
