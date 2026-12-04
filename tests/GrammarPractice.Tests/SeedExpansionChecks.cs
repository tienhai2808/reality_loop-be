using System.Text.Json;
using Domain.GrammarPractice;
using Domain.LearningProfiles;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Npgsql;

namespace GrammarPractice.Tests;

internal static class SeedExpansionChecks
{
    private static readonly string[] PointCodes =
    [
        "time-ni", "action-location-de", "existence-arimasu", "existence-imasu", "i-adjectives",
        "i-adjective-negation", "i-adjective-past", "na-adjectives", "adjective-noun", "likes-dislikes"
    ];

    public static async Task RunAsync(string database)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql(database,
            provider => provider.MigrationsHistoryTable("__ef_migrations_history")).Options;
        await using var db = new ApplicationDbContext(options);
        var migrator = db.GetService<IMigrator>();
        const string previous = "20261117065515_AddGrammarPointProgress";
        await migrator.MigrateAsync(previous);
        var originals = await db.GrammarExercises.AsNoTracking().OrderBy(exercise => exercise.Id).ToArrayAsync();
        var originalTranslations = await db.GrammarExerciseTranslations.AsNoTracking().OrderBy(translation => translation.Id).ToArrayAsync();
        var originalJson = JsonSerializer.Serialize(originals);
        var originalTranslationJson = JsonSerializer.Serialize(originalTranslations);
        Check.That(originals.Length == 200 && originalTranslations.Length == 400, "Previous migration retains exactly the original question set.");

        var now = new DateTimeOffset(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);
        var profile = LearningProfile.Create(6601, 6000, "ja", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, now);
        var language = await db.Languages.SingleAsync(language => language.Code == "ja");
        var originalPoint = await db.GrammarPoints.SingleAsync(point => point.LanguageId == language.Id && point.Code == "noun-copula");
        var oldQuestions = originals.Where(exercise => exercise.GrammarPointId == originalPoint.Id).Take(5)
            .Select((exercise, index) => GrammarPracticeQuestion.Create(6800 + index, exercise,
                originalTranslations.Single(translation => translation.GrammarExerciseId == exercise.Id && translation.Locale == "vi"),
                originalPoint, language, [0, 1, 2, 3])).ToArray();
        db.LearningProfiles.Add(profile);
        db.GrammarPracticeSessions.Add(GrammarPracticeSession.Create(6700, profile, language, oldQuestions, now, originalPoint));
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        await migrator.MigrateAsync("20261201151449_ExpandJapaneseGrammarExercises");

        var originalIds = originals.Select(exercise => exercise.Id).ToArray();
        var translationIds = originalTranslations.Select(translation => translation.Id).ToArray();
        Check.That(JsonSerializer.Serialize(await db.GrammarExercises.AsNoTracking().Where(exercise => originalIds.Contains(exercise.Id)).OrderBy(exercise => exercise.Id).ToArrayAsync()) == originalJson &&
            JsonSerializer.Serialize(await db.GrammarExerciseTranslations.AsNoTracking().Where(translation => translationIds.Contains(translation.Id)).OrderBy(translation => translation.Id).ToArrayAsync()) == originalTranslationJson,
            "Upgrade preserves all existing exercise and translation fields byte for byte in serialized snapshots.");
        var assembly = db.GetService<IMigrationsAssembly>();
        var migration = assembly.CreateMigration(assembly.Migrations.Single(row => row.Key.EndsWith("_ExpandJapaneseGrammarExercises")).Value, db.Database.ProviderName!);
        Check.That(migration.UpOperations.All(operation => operation is InsertDataOperation { Table: "grammar_exercises" or "grammar_exercise_translations" }) &&
            migration.UpOperations.OfType<InsertDataOperation>().Where(operation => operation.Table == "grammar_exercises").Sum(operation => operation.Values.GetLength(0)) == 100 &&
            migration.UpOperations.OfType<InsertDataOperation>().Where(operation => operation.Table == "grammar_exercise_translations").Sum(operation => operation.Values.GetLength(0)) == 200,
            "Expansion migration only inserts 100 questions and 200 translations.");

        var points = await db.GrammarPoints.Where(point => point.LanguageId == language.Id && PointCodes.Contains(point.Code))
            .OrderBy(point => point.SortOrder).ToArrayAsync();
        Check.That(points.Select(point => point.Code).SequenceEqual(PointCodes) && points.Select(point => point.SortOrder).SequenceEqual(Enumerable.Range(10, 10)),
            "Coverage follows exactly the next ten catalog points.");
        var pointIds = points.Select(point => point.Id).ToArray();
        var exercises = await db.GrammarExercises.Where(exercise => pointIds.Contains(exercise.GrammarPointId)).OrderBy(exercise => exercise.SortOrder).ToArrayAsync();
        var exerciseIds = exercises.Select(exercise => exercise.Id).ToArray();
        var translations = await db.GrammarExerciseTranslations.Where(translation => exerciseIds.Contains(translation.GrammarExerciseId)).ToArrayAsync();
        Check.That(exercises.Length == 100 && translations.Length == 200 && exercises.GroupBy(exercise => exercise.GrammarPointId).All(group => group.Count() == 10),
            "Each newly covered point has ten questions and two translations per question.");
        foreach (var exercise in exercises)
        {
            Check.That(exercise.IsPublished && exercise.Version == 1 && exercise.CreatedAt == new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero) &&
                exercise.CreatedAt == exercise.UpdatedAt && exercise.Options.Length == 4 && exercise.Options.Distinct().Count() == 4,
                "Every new exercise has valid publication, version, time and four distinct options.");
            var localized = translations.Where(translation => translation.GrammarExerciseId == exercise.Id).OrderBy(translation => translation.Locale).ToArray();
            Check.That(localized.Select(translation => translation.Locale).SequenceEqual(new[] { "en", "vi" }) && localized.All(translation =>
                translation.Version == 1 && translation.CreatedAt == exercise.CreatedAt && translation.Explanation.Contains(
                    exercise.Prompt.Replace("{blank}", exercise.Options[exercise.CorrectOptionIndex], StringComparison.Ordinal), StringComparison.Ordinal)),
                "Both explanations contain the completed sentence using the correct option.");
        }
        foreach (var point in points)
        {
            foreach (var locale in new[] { "vi", "en" })
            {
                var selected = exercises.Where(exercise => exercise.GrammarPointId == point.Id).ToArray();
                var questions = selected.Select((exercise, index) => GrammarPracticeQuestion.Create(70000 + index, exercise,
                    translations.Single(translation => translation.GrammarExerciseId == exercise.Id && translation.Locale == locale),
                    point, language, [3, 1, 0, 2])).ToArray();
                var session = GrammarPracticeSession.Create(71000, profile, language, questions, now, point);
                foreach (var item in session.Items) session.Answer(item.Id, item.CorrectOptionIndex, now);
                Check.That(session.Status == GrammarPracticeSessionStatus.Completed && session.Items.All(item => item.IsCorrect == true),
                    "Every new point supports a full ten-question session in Vietnamese and English.");
            }
        }

        var newPoint = points[0];
        var newQuestions = exercises.Where(exercise => exercise.GrammarPointId == newPoint.Id).Take(5).Select((exercise, index) =>
            GrammarPracticeQuestion.Create(6900 + index, exercise, translations.Single(translation => translation.GrammarExerciseId == exercise.Id && translation.Locale == "vi"),
                newPoint, language, [0, 1, 2, 3])).ToArray();
        db.GrammarPracticeSessions.Add(GrammarPracticeSession.Create(6750, profile, language, newQuestions, now, newPoint));
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        try
        {
            await migrator.MigrateAsync(previous);
            throw new InvalidOperationException("Rollback must reject deletion of a question referenced by practice history.");
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            Check.That(true, "Existing source FK protects issued new questions during rollback.");
        }
        Check.That(await db.GrammarExercises.CountAsync() == 300 && await db.GrammarExerciseTranslations.CountAsync() == 600 &&
            await db.GrammarPracticeSessionItems.CountAsync() == 10, "Failed rollback restores every translation and preserves both sessions.");
        await db.GrammarPracticeSessions.Where(session => session.Id == 6750).ExecuteDeleteAsync();
        await migrator.MigrateAsync(previous);
        Check.That(await db.GrammarExercises.CountAsync() == 200 && await db.GrammarExerciseTranslations.CountAsync() == 400 &&
            await db.GrammarPracticeSessions.AnyAsync(session => session.Id == 6700) && await db.GrammarPracticeSessionItems.CountAsync() == 5 &&
            await db.LearningProfiles.AnyAsync(profile => profile.Id == 6601), "Rollback removes only new seed and preserves the old session and owner.");
        await migrator.MigrateAsync("20261201151449_ExpandJapaneseGrammarExercises");
        await migrator.MigrateAsync("20261201151449_ExpandJapaneseGrammarExercises");
        Check.That(await db.GrammarExercises.CountAsync() == 300 && await db.GrammarExerciseTranslations.CountAsync() == 600 &&
            !db.Database.HasPendingModelChanges(), "Up, Down and repeated Up preserve deterministic seed without duplicates.");
        await db.LearningProfiles.Where(profile => profile.Id == 6601).ExecuteDeleteAsync();
        await migrator.MigrateAsync();
    }
}
