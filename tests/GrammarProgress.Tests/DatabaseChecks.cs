using Domain.GrammarPractice;
using Domain.LearningProfiles;
using Domain.LearningProgress;
using Domain.Users;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Npgsql;

namespace GrammarProgress.Tests;

internal static class DatabaseChecks
{
    public static async Task RunAsync(string database)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql(database,
            provider => provider.MigrationsHistoryTable("__ef_migrations_history")).Options;
        ApplicationDbContext Context() => new(options);
        await using var connection = new NpgsqlConnection(database);
        await connection.OpenAsync();
        async Task<long> Scalar(string sql)
        {
            await using var command = new NpgsqlCommand(sql, connection);
            return Convert.ToInt64(await command.ExecuteScalarAsync());
        }
        async Task Reject(string sql, string sqlState)
        {
            await using var command = new NpgsqlCommand(sql, connection);
            try { await command.ExecuteNonQueryAsync(); }
            catch (PostgresException exception) when (exception.SqlState == sqlState)
            {
                Check.That(true, "PostgreSQL rejects an invalid persisted state.");
                return;
            }
            throw new InvalidOperationException("PostgreSQL accepted invalid SQL: " + sql);
        }
        if (await Scalar("SELECT count(*) FROM information_schema.tables WHERE table_schema = 'public'") != 0)
            throw new InvalidOperationException("Test database must be empty. Existing data will not be deleted.");

        await using var db = Context();
        var migrator = db.GetService<IMigrator>();
        const string previous = "20261111042903_AddGrammarPractice";
        await migrator.MigrateAsync(previous);
        var now = DomainChecks.Now.ToUniversalTime();
        db.Users.AddRange(User.Create(1000, "a@grammar-progress.invalid", "A", "Test", null, now),
            User.Create(2000, "b@grammar-progress.invalid", "B", "Test", null, now),
            User.Create(3000, "history@grammar-progress.invalid", "History", "Test", null, now));
        var profile = LearningProfile.Create(1001, 1000, "ja", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, now);
        var germanProfile = LearningProfile.Create(1002, 1000, "de", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Work, null, now);
        var otherProfile = LearningProfile.Create(2001, 2000, "ja", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Travel, null, now);
        var historyProfile = LearningProfile.Create(3001, 3000, "ja", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, now);
        db.LearningProfiles.AddRange(profile, germanProfile, otherProfile, historyProfile);
        var japanese = await db.Languages.SingleAsync(language => language.Code == "ja");
        var german = await db.Languages.SingleAsync(language => language.Code == "de");
        var points = await db.GrammarPoints.Where(point => point.LanguageId == japanese.Id).OrderBy(point => point.SortOrder).ThenBy(point => point.Id).ToArrayAsync();
        var germanPoint = await db.GrammarPoints.Where(point => point.LanguageId == german.Id).OrderByDescending(point => point.SortOrder).FirstAsync();
        var sources = await db.GrammarExercises.Where(exercise => exercise.GrammarPointId == points[0].Id).OrderBy(exercise => exercise.Id).Take(5).ToArrayAsync();
        var sourceIds = sources.Select(exercise => exercise.Id).ToArray();
        var translations = await db.GrammarExerciseTranslations.Where(translation => sourceIds.Contains(translation.GrammarExerciseId) && translation.Locale == "vi").ToArrayAsync();
        var questions = sources.Select((exercise, index) => GrammarPracticeQuestion.Create(9100 + index, exercise,
            translations.Single(translation => translation.GrammarExerciseId == exercise.Id), points[0], japanese, [0, 1, 2, 3])).ToArray();
        db.GrammarPracticeSessions.Add(GrammarPracticeSession.Create(9000, historyProfile, japanese, questions, now, points[0]));
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        await migrator.MigrateAsync();
        Check.That(!db.Database.HasPendingModelChanges(), "Runtime model matches the migration snapshot.");
        Check.That(await db.Users.CountAsync() == 3 && await db.LearningProfiles.CountAsync() == 4 &&
            await db.GrammarPoints.CountAsync() == 100 && await db.GrammarExercises.CountAsync() == 1000 &&
            await db.GrammarExerciseTranslations.CountAsync() == 2000 && await db.GrammarPracticeSessions.CountAsync() == 1 &&
            await db.GrammarPracticeSessionItems.CountAsync() == 5, "Upgrade preserves profiles, catalogs and issued practice history.");
        Check.That(!await db.GrammarPointProgress.AnyAsync(), "The new progress table starts empty.");

        var metadata = db.Model.FindEntityType(typeof(GrammarPointProgress))!;
        Check.That(metadata.GetTableName() == "grammar_point_progress" && metadata.GetProperties().Count() == 9 &&
            !metadata.GetProperties().Any(property => property.IsShadowProperty()), "Mapping has exactly the intended columns.");
        Check.That(metadata.FindProperty(nameof(GrammarPointProgress.Id))!.ValueGenerated == ValueGenerated.Never &&
            metadata.FindProperty(nameof(GrammarPointProgress.Version))!.IsConcurrencyToken &&
            metadata.FindProperty(nameof(GrammarPointProgress.Version))!.ValueGenerated == ValueGenerated.Never,
            "Snowflake IDs and application-managed versions follow project conventions.");
        Check.That(metadata.FindProperty(nameof(GrammarPointProgress.Status))!.GetMaxLength() == 32 &&
            metadata.FindProperty(nameof(GrammarPointProgress.Status))!.GetTypeMapping().Converter!.ProviderClrType == typeof(string),
            "Status persists enum names as strings.");
        Check.That(metadata.GetProperties().Where(property => property.ClrType == typeof(DateTimeOffset) || property.ClrType == typeof(DateTimeOffset?))
            .All(property => property.GetColumnType() == "timestamp with time zone"), "Every timestamp is timestamptz.");
        var indexes = metadata.GetIndexes().ToArray();
        Check.That(indexes.Length == 2 && indexes.Any(index => index.IsUnique && index.Properties.Select(property => property.Name)
            .SequenceEqual(new[] { nameof(GrammarPointProgress.LearningProfileId), nameof(GrammarPointProgress.GrammarPointId) })),
            "Unique profile/point index covers the profile query prefix without redundant indexes.");
        Check.That(metadata.GetForeignKeys().Single(key => key.PrincipalEntityType.ClrType == typeof(LearningProfile)).DeleteBehavior == DeleteBehavior.Cascade &&
            metadata.GetForeignKeys().Single(key => key.PrincipalEntityType.ClrType == typeof(Domain.Grammar.GrammarPoint)).DeleteBehavior == DeleteBehavior.Restrict,
            "Profile cascades and catalog restricts deletion.");
        Check.That(!db.GetService<IDesignTimeModel>().Model.FindEntityType(typeof(GrammarPointProgress))!.GetSeedData().Any(),
            "Personal progress has no seed rows.");
        var assembly = db.GetService<IMigrationsAssembly>();
        var migration = assembly.CreateMigration(assembly.Migrations.Single(row => row.Key.EndsWith("_AddGrammarPointProgress")).Value, db.Database.ProviderName!);
        Check.That(migration.UpOperations.Count == 3 && migration.UpOperations.All(operation => operation switch
        {
            CreateTableOperation table => table.Name == "grammar_point_progress",
            CreateIndexOperation index => index.Table == "grammar_point_progress",
            _ => false
        }), "Migration adds one table and two indexes.");
        Check.That(migration.DownOperations.Count == 1 && migration.DownOperations.Single() is DropTableOperation { Name: "grammar_point_progress" },
            "Rollback is limited to the new module table.");

        db.GrammarPointProgress.Add(GrammarPointProgress.Create(4000, profile, points[0], japanese, DomainChecks.Now));
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        var stored = await db.GrammarPointProgress.SingleAsync(progress => progress.Id == 4000);
        Check.That(stored.Status == GrammarPointProgressStatus.Learning && stored.Version == 1 && stored.CompletedAt is null &&
            stored.LastStudiedAt == now && stored.CreatedAt.Offset == TimeSpan.Zero, "Progress round-trips through PostgreSQL with UTC timestamps.");
        Check.That(await Scalar("SELECT count(*) FROM grammar_point_progress WHERE status = 'Learning' AND version = 1") == 1,
            "Persisted enum and version have the intended values.");
        foreach (var assignment in new[]
        {
            "id = 0", "learning_profile_id = 0", "grammar_point_id = 0", "version = 0", "version = -1", "status = 'NotStarted'",
            "completed_at = created_at", "status = 'Completed'", "updated_at = created_at - interval '1 second'",
            "last_studied_at = created_at - interval '1 second'", "last_studied_at = updated_at + interval '1 second'"
        })
            await Reject($"UPDATE grammar_point_progress SET {assignment} WHERE id = 4000", PostgresErrorCodes.CheckViolation);
        await Reject("UPDATE grammar_point_progress SET status = NULL WHERE id = 4000", PostgresErrorCodes.NotNullViolation);
        await Reject("UPDATE grammar_point_progress SET learning_profile_id = 99999 WHERE id = 4000", PostgresErrorCodes.ForeignKeyViolation);
        await Reject("UPDATE grammar_point_progress SET grammar_point_id = 99999 WHERE id = 4000", PostgresErrorCodes.ForeignKeyViolation);
        await Reject("""
            INSERT INTO grammar_point_progress (id, learning_profile_id, grammar_point_id, status, last_studied_at, version, created_at, updated_at)
            SELECT 4001, learning_profile_id, grammar_point_id, status, last_studied_at, version, created_at, updated_at
            FROM grammar_point_progress WHERE id = 4000
            """, PostgresErrorCodes.UniqueViolation);
        db.GrammarPointProgress.AddRange(GrammarPointProgress.Create(4002, profile, points[1], japanese, now),
            GrammarPointProgress.Create(4003, otherProfile, points[0], japanese, now),
            GrammarPointProgress.Create(4004, germanProfile, germanPoint, german, now));
        await db.SaveChangesAsync();
        Check.That(await db.GrammarPointProgress.CountAsync() == 4, "Profiles and points track progress independently across languages and users.");

        await using (var winner = Context())
        await using (var stale = Context())
        {
            var current = await winner.GrammarPointProgress.SingleAsync(progress => progress.Id == 4000);
            var outdated = await stale.GrammarPointProgress.SingleAsync(progress => progress.Id == 4000);
            current.MarkCompleted(now.AddMinutes(1));
            outdated.RecordStudy(now.AddMinutes(1));
            await winner.SaveChangesAsync();
            try
            {
                await stale.SaveChangesAsync();
                throw new InvalidOperationException("A stale progress update must fail.");
            }
            catch (DbUpdateConcurrencyException) { Check.That(true, "Optimistic concurrency rejects a stale writer."); }
        }
        db.ChangeTracker.Clear();
        stored = await db.GrammarPointProgress.SingleAsync(progress => progress.Id == 4000);
        Check.That(stored.Status == GrammarPointProgressStatus.Completed && stored.Version == 2 && stored.CompletedAt == now.AddMinutes(1),
            "The winning completion remains intact after a concurrency conflict.");
        await Reject("UPDATE grammar_point_progress SET completed_at = created_at - interval '1 second' WHERE id = 4000", PostgresErrorCodes.CheckViolation);
        await Reject("UPDATE grammar_point_progress SET completed_at = last_studied_at + interval '1 second' WHERE id = 4000", PostgresErrorCodes.CheckViolation);
        await Reject("UPDATE grammar_point_progress SET completed_at = NULL WHERE id = 4000", PostgresErrorCodes.CheckViolation);
        stored.RecordStudy(now.AddMinutes(2));
        await db.SaveChangesAsync();
        Check.That(stored.Version == 3 && stored.CompletedAt == now.AddMinutes(1), "Reviewing preserves the stored completion timestamp.");
        stored.RestartLearning(now.AddMinutes(3));
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        stored = await db.GrammarPointProgress.SingleAsync(progress => progress.Id == 4000);
        Check.That(stored.Status == GrammarPointProgressStatus.Learning && stored.CompletedAt is null && stored.Version == 4 && stored.CreatedAt == now,
            "Restart persists a new learning state and retains the initial start.");

        async Task<bool> InsertConcurrent(long id)
        {
            await using var context = Context();
            context.GrammarPointProgress.Add(GrammarPointProgress.Create(id, profile, points[2], japanese, now));
            try { await context.SaveChangesAsync(); return true; }
            catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
            { return false; }
        }
        var inserts = await Task.WhenAll(InsertConcurrent(4005), InsertConcurrent(4006));
        Check.That(inserts.Count(inserted => inserted) == 1 && await db.GrammarPointProgress.CountAsync(progress =>
            progress.LearningProfileId == profile.Id && progress.GrammarPointId == points[2].Id) == 1,
            "Concurrent creation of the same profile/point pair has one winner.");
        await Reject($"DELETE FROM grammar_points WHERE id = {germanPoint.Id}", PostgresErrorCodes.ForeignKeyViolation);
        Check.That(await db.GrammarPoints.CountAsync() == 100 && await db.GrammarExercises.CountAsync() == 1000,
            "Rejected catalog deletion preserves its catalog graph.");
        await db.LearningProfiles.Where(profile => profile.Id == 1001).ExecuteDeleteAsync();
        Check.That(await db.GrammarPointProgress.CountAsync() == 2 && !await db.GrammarPointProgress.AnyAsync(progress => progress.LearningProfileId == 1001),
            "Deleting a profile cascades its progress and preserves other profiles.");
        await db.Users.Where(user => user.Id == 2000).ExecuteDeleteAsync();
        Check.That(await db.GrammarPointProgress.CountAsync() == 1 && !await db.LearningProfiles.AnyAsync(profile => profile.Id == 2001),
            "Deleting a user cascades their profile and progress.");
        Check.That(await db.GrammarPracticeSessions.CountAsync() == 1 && await db.GrammarPracticeSessionItems.CountAsync() == 5 &&
            await db.LearningProfiles.AllAsync(profile => profile.Version == 1), "Other history and profile versions stay consistent.");

        db.ChangeTracker.Clear();
        await migrator.MigrateAsync(previous);
        Check.That(await Scalar("SELECT count(*) FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'grammar_point_progress'") == 0 &&
            await db.Users.CountAsync() == 2 && await db.LearningProfiles.CountAsync() == 2 &&
            await db.GrammarPracticeSessions.CountAsync() == 1 && await db.GrammarPracticeSessionItems.CountAsync() == 5 &&
            await db.GrammarPoints.CountAsync() == 100, "Rollback removes grammar progress while preserving previous schema and data.");
        await migrator.MigrateAsync();
        await migrator.MigrateAsync();
        Check.That(!await db.GrammarPointProgress.AnyAsync() && !db.Database.HasPendingModelChanges() &&
            await db.GrammarExercises.CountAsync() == 1000, "Repeated migration recreates an empty personal table and a stable model.");
    }
}
