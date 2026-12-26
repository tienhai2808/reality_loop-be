using Domain.Curriculum;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace Curriculum.Tests;

internal static class ModelChecks
{
    internal static readonly Type[] Types = [typeof(LearningCourse), typeof(LearningUnit), typeof(LearningLesson), typeof(LearningLessonActivity),
        typeof(LearningCourseTranslation), typeof(LearningUnitTranslation), typeof(LearningLessonTranslation)];
    internal static ApplicationDbContext Context(string database) => new(new DbContextOptionsBuilder<ApplicationDbContext>()
        .UseNpgsql(database, options => options.MigrationsHistoryTable("__ef_migrations_history")).Options);
    internal static void Run()
    {
        using var db = Context("Host=localhost;Database=unused;Username=unused");
        var model = db.GetService<IDesignTimeModel>().Model;
        foreach (var type in Types)
        {
            var entity = model.FindEntityType(type)!;
            Check.That(entity.FindProperty("Id")!.ValueGenerated == ValueGenerated.Never && entity.FindProperty("Version")!.IsConcurrencyToken &&
                entity.GetProperties().All(property => !property.IsShadowProperty()), "IDs use Snowflake and all FK columns/concurrency tokens are explicit.");
            Check.That(!entity.GetSeedData().Any(), "The structural catalog starts empty for deliberate curriculum authoring.");
            foreach (var timestamp in entity.GetProperties().Where(property => property.ClrType == typeof(DateTimeOffset)))
                Check.That(timestamp.GetColumnType() == "timestamp with time zone", "Every timestamp persists as timestamptz.");
        }
        var activity = model.FindEntityType(typeof(LearningLessonActivity))!;
        Check.That(activity.FindProperty("Kind")!.GetTypeMapping().Converter!.ProviderClrType == typeof(string), "Activity enum names persist as strings.");
        Check.That(activity.GetForeignKeys().Count() == 9 && activity.GetForeignKeys().Count(key => key.DeleteBehavior == DeleteBehavior.Restrict) == 8,
            "Every typed catalog link has a real FK with source deletion protection.");
        Check.That(activity.GetIndexes().Count(index => index.GetFilter() != null) == 8, "Sparse source FK indexes omit null source rows.");
        Check.That(activity.GetForeignKeys().Any(key => key.Properties.Select(property => property.Name).SequenceEqual(new[] { "LearningLessonId", "LanguageId" }) && key.DeleteBehavior == DeleteBehavior.Cascade),
            "An activity's parent FK also enforces the language scope.");
        foreach (var type in new[] { typeof(LearningUnit), typeof(LearningLesson) })
            Check.That(model.FindEntityType(type)!.GetForeignKeys().Single().Properties.Any(property => property.Name == "LanguageId"), "Every hierarchy edge carries its language FK.");
        foreach (var type in new[] { typeof(LearningCourseTranslation), typeof(LearningUnitTranslation), typeof(LearningLessonTranslation) })
        {
            var entity = model.FindEntityType(type)!;
            Check.That(entity.GetIndexes().Count() == 1 && entity.GetIndexes().Single().IsUnique && entity.GetIndexes().Single().Properties.Last().Name == "Locale",
                "A single parent/locale unique index covers translation reads and FK lookup.");
        }
        var assembly = db.GetService<IMigrationsAssembly>();
        var migration = assembly.CreateMigration(assembly.Migrations.Single(row => row.Key.EndsWith("_AddLearningCurriculum", StringComparison.Ordinal)).Value, db.Database.ProviderName!);
        Check.That(migration.UpOperations.All(operation => operation is CreateTableOperation or CreateIndexOperation or AddUniqueConstraintOperation) &&
            migration.UpOperations.OfType<CreateTableOperation>().Count() == 7 && migration.UpOperations.OfType<AddUniqueConstraintOperation>().Count() == 5,
            "Migration adds exactly seven tables, their indexes and five source scope keys.");
        Check.That(!db.Database.HasPendingModelChanges(), "The migration snapshot exactly matches the model.");
    }
}
