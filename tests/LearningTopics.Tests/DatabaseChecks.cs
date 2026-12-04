using System.Text.Json;
using Domain.LearningProfiles;
using Domain.LearningTopics;
using Domain.Users;
using Domain.VocabularyLearning;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Npgsql;

namespace LearningTopics.Tests;

internal static class DatabaseChecks
{
    public static async Task RunAsync(string database)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql(database,
            provider => provider.MigrationsHistoryTable("__ef_migrations_history")).Options;
        await using var db = new ApplicationDbContext(options);
        await using var connection = new NpgsqlConnection(database);
        await connection.OpenAsync();
        async Task<long> Scalar(string sql)
        {
            await using var command = new NpgsqlCommand(sql, connection);
            return Convert.ToInt64(await command.ExecuteScalarAsync());
        }
        async Task Reject(string sql, string state)
        {
            await using var command = new NpgsqlCommand(sql, connection);
            try { await command.ExecuteNonQueryAsync(); }
            catch (PostgresException exception) when (exception.SqlState == state) { Check.That(true, "Database rejects invalid data."); return; }
            throw new InvalidOperationException("Invalid data was accepted: " + sql);
        }
        if (await Scalar("SELECT count(*) FROM information_schema.tables WHERE table_schema = 'public'") != 0)
            throw new InvalidOperationException("The test database must be empty.");
        var migrator = db.GetService<IMigrator>();
        const string previous = "20261201151449_ExpandJapaneseGrammarExercises";
        await migrator.MigrateAsync(previous);
        var oldVocabulary = JsonSerializer.Serialize(await db.VocabularyEntries.AsNoTracking().OrderBy(entry => entry.Id).ToArrayAsync());
        var oldRules = JsonSerializer.Serialize(await db.PronunciationRules.AsNoTracking().OrderBy(rule => rule.Id).ToArrayAsync());
        const string numbers = "20261202113624_AddNumberLearningTopics";
        await migrator.MigrateAsync(numbers);
        Check.That(!db.Database.HasPendingModelChanges(), "Model and snapshot agree.");
        Check.That(await db.LearningTopics.CountAsync() == 2 && await db.LearningTopicItems.CountAsync() == 116 &&
            await db.LearningTopicTranslations.CountAsync() == 4 && await db.LearningTopicRules.CountAsync() == 12,
            "Two topics each have 58 items, two translations and six rules.");
        Check.That(await db.VocabularyEntries.CountAsync() == 488 && await db.VocabularySenses.CountAsync() == 490 &&
            await db.VocabularySenseTranslations.CountAsync() == 980 && await db.PronunciationRules.CountAsync() == 36,
            "Missing number vocabulary and rules are seeded with aligned translations.");
        Check.That(JsonSerializer.Serialize(await db.VocabularyEntries.AsNoTracking().Where(entry => entry.Id < 1563703640093356032L).OrderBy(entry => entry.Id).ToArrayAsync()) == oldVocabulary &&
            JsonSerializer.Serialize(await db.PronunciationRules.AsNoTracking().Where(rule => rule.Id < 1563703640093356032L).OrderBy(rule => rule.Id).ToArrayAsync()) == oldRules,
            "Every pre-existing vocabulary and rule field is preserved.");
        var allSeeds = db.GetService<IDesignTimeModel>().Model.GetEntityTypes().SelectMany(type => type.GetSeedData()).ToArray();
        var ids = allSeeds.Select(row => (long)row["Id"]!).ToArray();
        Check.That(ids.Distinct().Count() == ids.Length && ids.All(id => ((id >> 12) & 1023) == 1023), "All seed IDs remain unique in the reserved Snowflake generator.");
        foreach (var type in new[] { typeof(LearningTopic), typeof(LearningTopicItem), typeof(LearningTopicRule), typeof(LearningTopicTranslation) })
        {
            var metadata = db.Model.FindEntityType(type)!;
            Check.That(!metadata.GetProperties().Any(property => property.IsShadowProperty()) && metadata.FindProperty("Version")!.IsConcurrencyToken &&
                metadata.FindProperty("Id")!.ValueGenerated == ValueGenerated.Never, "Mappings follow ID and concurrency conventions without shadow properties.");
        }
        var items = await db.LearningTopicItems.AsNoTracking().ToArrayAsync();
        Check.That(items.Count(item => item.VocabularyEntryId < 1563703640093356032L) == 28, "Twenty-eight existing vocabulary entries are reused.");
        Check.That(items.GroupBy(item => item.LearningTopicId).All(group => group.Select(item => item.SortOrder).Order().SequenceEqual(Enumerable.Range(0, 58))), "Topic reference order is stable and complete.");
        var entries = await db.VocabularyEntries.AsNoTracking().ToDictionaryAsync(entry => entry.Id);
        foreach (var item in items)
        {
            var entry = entries[item.VocabularyEntryId];
            Check.That(item.Accepts(entry.Reading ?? entry.Term, entry) && item.AcceptedAnswers.All(answer => item.Accepts(answer, entry)),
                "Every seeded primary reading and alternative can be graded.");
        }
        var topic = await db.LearningTopics.SingleAsync(topic => topic.Code == "numbers" && db.Languages.Any(language => language.Id == topic.LanguageId && language.Code == "ja"));
        var first = items.First(item => item.LearningTopicId == topic.Id);
        await Reject($"UPDATE learning_topic_items SET accepted_answers = ARRAY['','b'] WHERE id = {first.Id}", PostgresErrorCodes.CheckViolation);
        await Reject($"UPDATE learning_topic_items SET accepted_answers = ARRAY['a','A'] WHERE id = {first.Id}", PostgresErrorCodes.CheckViolation);
        await Reject($"UPDATE learning_topic_items SET accepted_answers = ARRAY[['a','b'],['c','d']] WHERE id = {first.Id}", PostgresErrorCodes.CheckViolation);
        await Reject($"UPDATE learning_topic_items SET vocabulary_entry_id = 1 WHERE id = {first.Id}", PostgresErrorCodes.ForeignKeyViolation);
        await Reject($"UPDATE learning_topics SET version = 0 WHERE id = {topic.Id}", PostgresErrorCodes.CheckViolation);
        await Reject($"DELETE FROM vocabulary_entries WHERE id = {first.VocabularyEntryId}", PostgresErrorCodes.ForeignKeyViolation);
        await Reject($"UPDATE learning_topic_translations SET locale = 'VI' WHERE learning_topic_id = {topic.Id}", PostgresErrorCodes.CheckViolation);
        await Reject($"UPDATE learning_topics SET updated_at = created_at - interval '1 second' WHERE id = {topic.Id}", PostgresErrorCodes.CheckViolation);

        var now = DomainChecks.Now;
        db.Users.Add(User.Create(50000, "learning-topics@test.invalid", "Topic", "Test", null, now));
        var profile = LearningProfile.Create(50001, 50000, "ja", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, now);
        db.LearningProfiles.Add(profile);
        var sense = await db.VocabularySenses.FirstAsync(sense => sense.Id >= 1563703640093357232L && sense.Id < 1563703640093357432L);
        var source = entries[sense.VocabularyEntryId];
        var language = await db.Languages.SingleAsync(language => language.Id == source.LanguageId);
        db.VocabularyLearningProgress.Add(VocabularyLearningProgress.Create(50002, profile, sense, source, language, now));
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        try
        {
            await migrator.MigrateAsync(previous);
            throw new InvalidOperationException("Rollback must preserve a learner's referenced vocabulary.");
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        { Check.That(true, "Rollback is blocked when new vocabulary is already being learned."); }
        Check.That(await db.LearningTopics.CountAsync() == 2 && await db.LearningTopicItems.CountAsync() == 116 &&
            await db.VocabularyLearningProgress.CountAsync() == 1, "Failed rollback restores the entire schema and seed graph.");
        await db.Users.Where(user => user.Id == 50000).ExecuteDeleteAsync();
        await migrator.MigrateAsync(previous);
        Check.That(await db.VocabularyEntries.CountAsync() == 400 && await db.PronunciationRules.CountAsync() == 24 &&
            await Scalar("SELECT count(*) FROM information_schema.tables WHERE table_name LIKE 'learning_topic%'") == 0,
            "Rollback removes only topic additions and preserves the old catalogs.");
        await migrator.MigrateAsync(numbers);
        await migrator.MigrateAsync(numbers);
        Check.That(await db.LearningTopicItems.CountAsync() == 116 && !db.Database.HasPendingModelChanges(), "Reapply and repeated migration are deterministic.");
    }
}
