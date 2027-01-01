using System.Text.Json;
using Domain.Languages;
using Domain.LearningProfiles;
using Domain.Reading;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql;

namespace Reading.Tests;

internal static class DatabaseChecks
{
    internal static async Task RunAsync(string database)
    {
        await using var db = ModelChecks.Context(database);
        await using var connection = new NpgsqlConnection(database);
        await connection.OpenAsync();
        async Task<long> Scalar(string sql)
        {
            await using var command = new NpgsqlCommand(sql, connection);
            return Convert.ToInt64(await command.ExecuteScalarAsync());
        }
        async Task Execute(string sql)
        {
            await using var command = new NpgsqlCommand(sql, connection);
            await command.ExecuteNonQueryAsync();
        }
        async Task Reject(string sql, string state)
        {
            try { await Execute(sql); }
            catch (PostgresException exception) when (exception.SqlState == state) { Check.That(true, "DB rejects invalid content/scope/state."); return; }
            throw new InvalidOperationException("Expected database rejection for " + sql);
        }
        if (await Scalar("SELECT count(*) FROM information_schema.tables WHERE table_schema = 'public'") != 0)
            throw new InvalidOperationException("Use an empty isolated reading_tests database.");
        var migrator = db.GetService<IMigrator>();
        const string previous = "20261208025557_AddListeningPracticeAndProgress";
        await migrator.MigrateAsync(previous);
        var now = DomainChecks.Now.ToUniversalTime();
        db.Users.Add(User.Create(7000, "reading@test.invalid", "Read", "Test", null, now));
        db.LearningProfiles.Add(LearningProfile.Create(7001, 7000, "ja", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, now));
        await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        var baselineTables = await ExistingTables(connection);
        var oldFingerprint = await Fingerprint(connection, baselineTables);
        await migrator.MigrateAsync();
        Check.That(oldFingerprint == await Fingerprint(connection, baselineTables), "Reading Up preserves every existing public table, including user data and audio/content URLs.");
        Check.That(await db.ReadingPassages.CountAsync() == 20 && await db.ReadingPassageTranslations.CountAsync() == 40 &&
            await db.ReadingQuestions.CountAsync() == 100 && await db.ReadingQuestionTranslations.CountAsync() == 200,
            "Migration inserts exactly 360 complete content rows.");
        var root = await db.ReadingPassages.AsNoTracking().OrderBy(row => row.Id).FirstAsync();
        var question = await db.ReadingQuestions.AsNoTracking().Where(row => row.ReadingPassageId == root.Id).OrderBy(row => row.SortOrder).FirstAsync();
        var originalOptions = question.Options;
        var copy = question.Options; copy[0] = "tampered";
        Check.That(question.Options.SequenceEqual(originalOptions) && question.CreatedAt.Offset == TimeSpan.Zero &&
            (await db.ReadingQuestions.AsNoTracking().SingleAsync(row => row.Id == question.Id)).Options.SequenceEqual(originalOptions), "EF materializes private arrays defensively and timestamps as UTC.");
        foreach (var assignment in new[] { "version=0", "language_id=0", "sort_order=-1", "code='bad_code'", "title=' '", "body=' '", "updated_at=created_at-interval '1 second'" })
            await Reject($"UPDATE reading_passages SET {assignment} WHERE id={root.Id}", PostgresErrorCodes.CheckViolation);
        foreach (var assignment in new[] { "passage_version=0", "version=0", "sort_order=-1", "prompt=' '", "code='9bad'",
            "options=ARRAY[]::varchar[]", "options=ARRAY['one']", "options=ARRAY['a','b','c','d','e']", "options=ARRAY['a',NULL]", "options=ARRAY['a','a']",
            "options=ARRAY['a',' ']", "options=ARRAY[['a','b'],['c','d']]", "options='[0:1]={a,b}'::varchar[]", "correct_option_index=-1", "correct_option_index=4" })
            await Reject($"UPDATE reading_questions SET {assignment} WHERE id={question.Id}", PostgresErrorCodes.CheckViolation);
        var translation = await db.ReadingQuestionTranslations.AsNoTracking().Where(row => row.ReadingQuestionId == question.Id && row.Locale == "vi").SingleAsync();
        foreach (var assignment in new[] { "question_version=0", "version=0", "locale='VI'", "prompt=' '", "explanation=' '",
            "options=ARRAY['a','a']", "options=ARRAY['a',NULL]", "options=ARRAY[['a','b'],['c','d']]", "options='[0:1]={a,b}'::varchar[]", "updated_at=created_at-interval '1 second'" })
            await Reject($"UPDATE reading_question_translations SET {assignment} WHERE id={translation.Id}", PostgresErrorCodes.CheckViolation);
        var passageTranslation = await db.ReadingPassageTranslations.AsNoTracking().Where(row => row.ReadingPassageId == root.Id && row.Locale == "vi").SingleAsync();
        foreach (var assignment in new[] { "passage_version=0", "locale='en_US'", "title=' '", "body=' '", "notes=' '", "version=0" })
            await Reject($"UPDATE reading_passage_translations SET {assignment} WHERE id={passageTranslation.Id}", PostgresErrorCodes.CheckViolation);
        await Reject($"UPDATE reading_questions SET options=NULL WHERE id={question.Id}", PostgresErrorCodes.NotNullViolation);
        await Reject($"UPDATE reading_passages SET body=NULL WHERE id={root.Id}", PostgresErrorCodes.NotNullViolation);
        await Reject($"UPDATE reading_passages SET title=repeat('x',201) WHERE id={root.Id}", PostgresErrorCodes.StringDataRightTruncation);
        await Reject($"UPDATE reading_questions SET options=ARRAY[repeat('x',251),'b'] WHERE id={question.Id}", PostgresErrorCodes.StringDataRightTruncation);
        await Reject($"UPDATE reading_questions SET reading_passage_id=999999 WHERE id={question.Id}", PostgresErrorCodes.ForeignKeyViolation);
        await Reject($"UPDATE reading_question_translations SET reading_question_id=999999 WHERE id={translation.Id}", PostgresErrorCodes.ForeignKeyViolation);
        await Reject($"UPDATE reading_passages SET language_id=999999 WHERE id={root.Id}", PostgresErrorCodes.ForeignKeyViolation);
        await Reject($"UPDATE reading_question_translations SET locale='en' WHERE id={translation.Id}", PostgresErrorCodes.UniqueViolation);
        await Reject($"UPDATE reading_passage_translations SET locale='en' WHERE id={passageTranslation.Id}", PostgresErrorCodes.UniqueViolation);
        var otherPassage = await db.ReadingPassages.AsNoTracking().Where(row => row.LanguageId == root.LanguageId && row.Id != root.Id).FirstAsync();
        await Reject($"UPDATE reading_passages SET code='{root.Code}' WHERE id={otherPassage.Id}", PostgresErrorCodes.UniqueViolation);
        var secondQuestion = await db.ReadingQuestions.AsNoTracking().Where(row => row.ReadingPassageId == root.Id && row.Id != question.Id).FirstAsync();
        await Reject($"UPDATE reading_questions SET code='{question.Code}' WHERE id={secondQuestion.Id}", PostgresErrorCodes.UniqueViolation);
        // Source edits may leave old dependent rows so they can be translated/refreshed deliberately.
        var edited = await db.ReadingPassages.SingleAsync(row => row.Id == root.Id);
        edited.Update("Edited title", "A replacement paragraph.", true, edited.SortOrder, now);
        await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        var stale = await db.ReadingQuestions.AsNoTracking().SingleAsync(row => row.Id == question.Id);
        Check.That(stale.PassageVersion == 1 && edited.Version == 2 && await db.ReadingQuestionTranslations.CountAsync(row => row.ReadingQuestionId == question.Id) == 2,
            "Editing a passage preserves dependent records with stale revision markers.");
        var refresh = await db.ReadingQuestions.SingleAsync(row => row.Id == question.Id);
        refresh.Update(edited, "Updated question?", ["First", "Second", "Third"], 1, true, refresh.SortOrder, now.AddMinutes(1));
        var localized = await db.ReadingQuestionTranslations.SingleAsync(row => row.Id == translation.Id);
        localized.Update(refresh, "Câu hỏi mới?", ["Một", "Hai", "Ba"], "Đáp án là Hai.", now.AddMinutes(1));
        var localizedPassage = await db.ReadingPassageTranslations.SingleAsync(row => row.Id == passageTranslation.Id);
        localizedPassage.Update(edited, "Tiêu đề mới", "Đoạn văn được cập nhật.", null, now.AddMinutes(1));
        await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        Check.That((await db.ReadingQuestions.AsNoTracking().SingleAsync(row => row.Id == question.Id)).PassageVersion == 2 &&
            (await db.ReadingQuestionTranslations.AsNoTracking().SingleAsync(row => row.Id == translation.Id)).QuestionVersion == 2,
            "Refresh persists compatible source revisions and array counts.");
        var coherent = await (from passage in db.ReadingPassages
            join item in db.ReadingQuestions on passage.Id equals item.ReadingPassageId
            join text in db.ReadingQuestionTranslations on item.Id equals text.ReadingQuestionId
            where passage.Id == root.Id && item.PassageVersion == passage.Version && text.QuestionVersion == item.Version && text.Locale == "vi"
            select item.Id).CountAsync();
        Check.That(coherent == 1, "A revision-aware read excludes all remaining stale questions/translations.");
        await using (var left = ModelChecks.Context(database))
        await using (var right = ModelChecks.Context(database))
        {
            var a = await left.ReadingQuestions.SingleAsync(row => row.Id == question.Id);
            var b = await right.ReadingQuestions.SingleAsync(row => row.Id == question.Id);
            a.Update(edited, "Left edit?", ["a", "b"], 0, true, 0, now.AddMinutes(2));
            b.Update(edited, "Right edit?", ["a", "b"], 1, true, 0, now.AddMinutes(2));
            async Task<bool> Save(Infrastructure.Persistence.ApplicationDbContext context)
            {
                try { await context.SaveChangesAsync(); return true; }
                catch (DbUpdateConcurrencyException) { return false; }
            }
            var results = await Task.WhenAll(Save(left), Save(right));
            Check.That(results.Count(result => result) == 1, "Competing content editors cannot overwrite the winner's question revision.");
        }
        db.Languages.Add(Language.Create(9700000, "es", "Español", true, 99, now));
        var customPassage = ReadingPassage.Create(9700001, 9700000, "custom", "Título", "Un texto breve.", true, 0, now);
        var customQuestion = ReadingQuestion.Create(9700002, customPassage, "q", "¿Dónde?", ["Aquí", "Allí"], 0, true, 0, now);
        db.ReadingPassages.Add(customPassage);
        db.ReadingQuestions.Add(customQuestion);
        db.ReadingPassageTranslations.Add(ReadingPassageTranslation.Create(9700003, customPassage, "vi", "Tiêu đề", "Đoạn ngắn.", null, now));
        db.ReadingQuestionTranslations.Add(ReadingQuestionTranslation.Create(9700004, customQuestion, "vi", "Ở đâu?", ["Ở đây", "Ở kia"], "Ở đây.", now));
        await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        await db.Languages.Where(row => row.Id == 9700000).ExecuteDeleteAsync();
        Check.That(!await db.ReadingPassages.AnyAsync(row => row.Id == 9700001) && !await db.ReadingQuestions.AnyAsync(row => row.Id == 9700002) &&
            !await db.ReadingPassageTranslations.AnyAsync(row => row.Id == 9700003) && !await db.ReadingQuestionTranslations.AnyAsync(row => row.Id == 9700004),
            "Generic language cascade removes the whole reading subtree for a newly added language.");
        var questionIds = await db.ReadingQuestions.Where(row => row.ReadingPassageId == root.Id).Select(row => row.Id).ToArrayAsync();
        await Reject($"DELETE FROM reading_passages WHERE id={root.Id}", PostgresErrorCodes.ForeignKeyViolation);
        // Latest seed references every passage. Verify its source protection above, then remove
        // the later modules before testing the reading catalog's own independent cascade.
        await migrator.MigrateAsync("20261218134315_AddReadingCatalog");
        await db.ReadingPassages.Where(row => row.Id == root.Id).ExecuteDeleteAsync();
        Check.That(!await db.ReadingQuestions.AnyAsync(row => row.ReadingPassageId == root.Id) &&
            !await db.ReadingPassageTranslations.AnyAsync(row => row.ReadingPassageId == root.Id) &&
            !await db.ReadingQuestionTranslations.AnyAsync(row => questionIds.Contains(row.ReadingQuestionId)) &&
            await db.ReadingPassages.CountAsync(row => row.LanguageId != root.LanguageId) == 10, "Deleting one passage cascades only its own questions/translations.");
        await migrator.MigrateAsync(previous);
        Check.That(await Scalar("SELECT count(*) FROM information_schema.tables WHERE table_schema='public' AND table_name IN ('reading_passages','reading_passage_translations','reading_questions','reading_question_translations')") == 0 &&
            oldFingerprint == await Fingerprint(connection, baselineTables), "Down removes the four new tables and preserves all prior catalog/user tables.");
        await migrator.MigrateAsync(); await migrator.MigrateAsync();
        Check.That(await db.ReadingPassages.CountAsync() == 20 && await db.ReadingQuestions.CountAsync() == 100 &&
            await db.ReadingQuestionTranslations.CountAsync() == 200 && oldFingerprint == await Fingerprint(connection, baselineTables) && !db.Database.HasPendingModelChanges(),
            "Up/reapply deterministically restores seed and preserves existing application data.");
    }

    private static async Task<IReadOnlyList<string>> ExistingTables(NpgsqlConnection connection)
    {
        var tables = new List<string>();
        await using (var command = new NpgsqlCommand("SELECT tablename FROM pg_tables WHERE schemaname='public' AND tablename <> '__ef_migrations_history' AND tablename NOT LIKE 'reading_%' ORDER BY tablename", connection))
        await using (var reader = await command.ExecuteReaderAsync())
            while (await reader.ReadAsync()) tables.Add(reader.GetString(0));
        return tables;
    }

    private static async Task<string> Fingerprint(NpgsqlConnection connection, IReadOnlyList<string> tables)
    {
        using var identifiers = new NpgsqlCommandBuilder();
        var hashes = new List<string>();
        foreach (var table in tables)
        {
            await using var command = new NpgsqlCommand($"SELECT md5(COALESCE(jsonb_agg(to_jsonb(t) ORDER BY to_jsonb(t)::text)::text,'')) FROM {identifiers.QuoteIdentifier(table)} AS t", connection);
            hashes.Add(table + "=" + (string)(await command.ExecuteScalarAsync())!);
        }
        return string.Join('|', hashes);
    }
}
