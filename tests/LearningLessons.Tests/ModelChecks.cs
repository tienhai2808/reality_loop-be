using Domain.LearningLessons;
using Domain.LearningProgress;
using Domain.GrammarPractice;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace LearningLessons.Tests;

internal static class ModelChecks
{
    internal static readonly Type[] Types = [typeof(LearningLessonSession), typeof(LearningLessonSessionItem), typeof(LearningLessonProgress)];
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
                entity.GetProperties().All(row => !row.IsShadowProperty()) && !entity.GetSeedData().Any(), "Personal rows use explicit Snowflake IDs, optimistic versions, explicit FKs and no fabricated history.");
            foreach (var property in entity.GetProperties().Where(row => row.ClrType == typeof(DateTimeOffset) || row.ClrType == typeof(DateTimeOffset?)))
                Check.That(property.GetColumnType() == "timestamp with time zone", "All event/receipt timestamps persist as timestamptz.");
        }
        var session = model.FindEntityType(typeof(LearningLessonSession))!;
        Check.That(session.FindProperty("Status")!.GetTypeMapping().Converter!.ProviderClrType == typeof(string), "Session enum names persist as strings.");
        Check.That(session.GetIndexes().Any(index => index.IsUnique && index.GetFilter() == "status = 'InProgress'" && index.Properties.Select(row => row.Name).SequenceEqual(new[] { "LearningProfileId", "LearningLessonId" })),
            "A partial unique key enforces one active attempt per profile and lesson.");
        var item = model.FindEntityType(typeof(LearningLessonSessionItem))!;
        Check.That(item.GetForeignKeys().Count() == 10 && item.GetForeignKeys().Count(key => key.PrincipalEntityType.ClrType.Name.Contains("Practice", StringComparison.Ordinal)) == 7,
            "Typed module results and handwriting character receipts have real ownership/source-scoped FKs.");
        Check.That(item.GetForeignKeys().Count(key => key.DeleteBehavior == DeleteBehavior.NoAction) == 7, "Module/character results use NO ACTION for deferred ownership constraints.");
        Check.That(item.GetIndexes().Count(index => index.GetFilter() != null) == 8, "Sparse module/template indexes do not index every null reference.");
        Check.That(model.FindEntityType(typeof(GrammarPracticeSession))!.FindProperty("GrammarPointId")!.IsNullable,
            "Ownership keys preserve mixed grammar sessions with a nullable point ID.");
        var assembly = db.GetService<IMigrationsAssembly>();
        var migration = assembly.CreateMigration(assembly.Migrations.Single(row => row.Key.EndsWith("_AddLearningLessonSessionsAndProgress", StringComparison.Ordinal)).Value, db.Database.ProviderName!);
        Check.That(migration.UpOperations.All(operation => operation is CreateTableOperation or CreateIndexOperation or AddUniqueConstraintOperation or SqlOperation) &&
            migration.UpOperations.OfType<CreateTableOperation>().Count() == 3 && migration.UpOperations.OfType<AddUniqueConstraintOperation>().Count() == 9,
            "Migration adds only three personal tables, indexes and nine scoped principal keys, without changing seeded content.");
        Check.That(!db.Database.HasPendingModelChanges(), "The migration snapshot matches the model.");
    }
}
