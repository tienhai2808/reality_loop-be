using Domain.LearningProfiles;
using Domain.LearningProgress;
using Domain.Reading;
using Domain.ReadingPractice;
using Domain.Users;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql;

namespace ReadingPractice.Tests;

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
            catch (PostgresException error) when (error.SqlState == state)
            { Check.That(true, "Database rejects invalid state or scope."); return; }
            throw new InvalidOperationException("Expected database rejection for " + sql);
        }
        if (await Scalar("SELECT count(*) FROM information_schema.tables WHERE table_schema='public'") != 0)
            throw new InvalidOperationException("Use an empty isolated reading_practice_tests database.");
        const string previous = "20261218134315_AddReadingCatalog";
        var migrator = db.GetService<IMigrator>();
        await migrator.MigrateAsync(previous);
        var now = DomainChecks.Now.ToUniversalTime();
        db.Users.AddRange(User.Create(7000, "reading-practice@test.invalid", "A", "Test", null, now),
            User.Create(8000, "other@test.invalid", "B", "Test", null, now));
        var profile = LearningProfile.Create(7001, 7000, "ja", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, now);
        var deProfile = LearningProfile.Create(7002, 7000, "de", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, now);
        var otherProfile = LearningProfile.Create(8001, 8000, "ja", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, now);
        db.LearningProfiles.AddRange(profile, deProfile, otherProfile);
        await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        var baselineTables = await ExistingTables(connection);
        var oldFingerprint = await Fingerprint(connection, baselineTables);
        await migrator.MigrateAsync();
        Check.That(oldFingerprint == await Fingerprint(connection, baselineTables), "Up preserves every existing table's data, including user/profile/content/audio values.");
        Check.That(await db.ReadingPracticeSessions.CountAsync() == 0 && await db.ReadingPracticeSessionItems.CountAsync() == 0 &&
            await db.ReadingPassageProgress.CountAsync() == 0, "Migration creates empty learner tables.");
        var language = await db.Languages.AsNoTracking().SingleAsync(row => row.Code == "ja");
        var passages = await db.ReadingPassages.AsNoTracking().Where(row => row.LanguageId == language.Id).OrderBy(row => row.SortOrder).ToArrayAsync();
        var passage = passages[0];
        var dePassage = await db.ReadingPassages.AsNoTracking().FirstAsync(row => row.LanguageId != language.Id);
        var source = await db.ReadingQuestions.AsNoTracking().Where(row => row.ReadingPassageId == passage.Id).OrderBy(row => row.SortOrder).ToArrayAsync();
        var sourceIds = source.Select(row => row.Id).ToArray();
        var translations = await db.ReadingQuestionTranslations.AsNoTracking().Where(row => sourceIds.Contains(row.ReadingQuestionId) && row.Locale == "vi")
            .ToDictionaryAsync(row => row.ReadingQuestionId);
        var text = await db.ReadingPassageTranslations.AsNoTracking().SingleAsync(row => row.ReadingPassageId == passage.Id && row.Locale == "vi");
        ReadingPracticeSession Session(long id, long firstItem, Guid? request = null, LearningProfile? owner = null, bool native = false) =>
            ReadingPracticeSession.Create(id, request ?? Guid.NewGuid(), owner ?? profile, passage, language, native ? null : text,
                source.Select((row, index) => ReadingPracticeQuestion.Create(firstItem + index, passage, row, translations[row.Id])).ToArray(), now);
        var original = Session(70000, 71000);
        var summary = ReadingPassageProgress.Create(75000, profile, passage, language, now);
        db.ReadingPracticeSessions.AddRange(original, Session(70001, 72000), Session(70002, 73000), Session(70003, 74000, native: true));
        db.ReadingPassageProgress.Add(summary);
        await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        var session = await db.ReadingPracticeSessions.Include(row => row.Items).SingleAsync(row => row.Id == 70000);
        summary = await db.ReadingPassageProgress.SingleAsync(row => row.Id == 75000);
        Check.That(session.Items.Count == 5 && session.Body == passage.Body && session.TranslatedBody == text.Body && session.Notes == text.Notes &&
            session.TranslationLocale == "vi" && session.TranslationVersion == text.Version && session.Items.First().Options.Length == 4 && session.CreatedAt.Offset == TimeSpan.Zero,
            "EF loads private collections, snapshot bodies/locales, defensive arrays and UTC timestamps.");
        var first = session.Items.OrderBy(row => row.Position).First();
        var options = first.Options; options[0] = "tampered";
        Check.That(first.Options[0] != "tampered", "Materialized arrays remain defensive.");
        await Reject($"UPDATE reading_practice_sessions SET request_id='{session.RequestId}' WHERE id=70001", PostgresErrorCodes.UniqueViolation);
        await using (var duplicate = ModelChecks.Context(database))
        {
            duplicate.ReadingPassageProgress.Add(ReadingPassageProgress.Create(75001, profile, passage, language, now));
            try { await duplicate.SaveChangesAsync(); throw new InvalidOperationException("Expected duplicate progress rejection."); }
            catch (DbUpdateException error) when (error.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
            { Check.That(true, "Database enforces one progress row per profile/passage."); }
        }
        var otherQuestion = await db.ReadingQuestions.AsNoTracking().FirstAsync(row => row.ReadingPassageId == passages[1].Id);
        await Reject($"UPDATE reading_practice_session_items SET reading_question_id={otherQuestion.Id} WHERE id={first.Id}", PostgresErrorCodes.ForeignKeyViolation);
        await Reject($"UPDATE reading_practice_session_items SET reading_passage_id={passages[1].Id} WHERE id={first.Id}", PostgresErrorCodes.ForeignKeyViolation);
        await Reject($"UPDATE reading_practice_sessions SET learning_profile_id={deProfile.Id} WHERE id=70000", PostgresErrorCodes.ForeignKeyViolation);
        await Reject($"UPDATE reading_practice_sessions SET target_language='de' WHERE id=70000", PostgresErrorCodes.ForeignKeyViolation);
        await Reject($"UPDATE reading_passage_progress SET reading_passage_id={dePassage.Id} WHERE id=75000", PostgresErrorCodes.ForeignKeyViolation);
        await Reject($"DELETE FROM reading_questions WHERE id={first.ReadingQuestionId}", PostgresErrorCodes.ForeignKeyViolation);
        await Reject($"DELETE FROM reading_passages WHERE id={passage.Id}", PostgresErrorCodes.ForeignKeyViolation);
        var second = session.Items.OrderBy(row => row.Position).Skip(1).First();
        await Reject($"UPDATE reading_practice_session_items SET position={first.Position} WHERE id={second.Id}", PostgresErrorCodes.UniqueViolation);
        await Reject($"UPDATE reading_practice_session_items SET reading_question_id={first.ReadingQuestionId} WHERE id={second.Id}", PostgresErrorCodes.UniqueViolation);
        foreach (var assignment in new[] { "version=0", "passage_version=0", "question_count=0", "question_count=101", "status='Unknown'", "explanation_language='VI'",
            "request_id='00000000-0000-0000-0000-000000000000'", "passage_code='bad_code'", "native_title=' '", "title=' '", "body=' '", "notes=' '",
            "translation_version=0", "translation_locale='fr'", "translated_body=NULL", "translation_locale=NULL", "ended_at=updated_at", "progress_recorded_at=updated_at", "updated_at=created_at-interval '1 second'" })
            await Reject($"UPDATE reading_practice_sessions SET {assignment} WHERE id=70000", PostgresErrorCodes.CheckViolation);
        foreach (var assignment in new[] { "question_version=0", "translation_version=0", "translation_locale='VI'", "position=100", "question_code='?'", "prompt=' '", "explanation=' '",
            "options=ARRAY[]::varchar[]", "options=ARRAY['a']", "options=ARRAY['a','b','c','d','e']", "options=ARRAY['a',NULL]", "options=ARRAY['a','a']", "options=ARRAY['a',' ']",
            "options=ARRAY[['a','b'],['c','d']]", "options='[0:1]={a,b}'::varchar[]", "correct_option_index=-1", "correct_option_index=4",
            "selected_option_index=0", "answered_at=updated_at", "version=2", "updated_at=created_at+interval '1 second'" })
            await Reject($"UPDATE reading_practice_session_items SET {assignment} WHERE id={first.Id}", PostgresErrorCodes.CheckViolation);
        await Reject($"UPDATE reading_practice_session_items SET options=NULL WHERE id={first.Id}", PostgresErrorCodes.NotNullViolation);
        await Reject($"UPDATE reading_practice_sessions SET body=repeat('x',12001) WHERE id=70000", PostgresErrorCodes.StringDataRightTruncation);
        await Reject($"UPDATE reading_practice_session_items SET options=ARRAY[repeat('x',251),'b'] WHERE id={first.Id}", PostgresErrorCodes.StringDataRightTruncation);
        foreach (var assignment in new[] { "version=0", "completed_session_count=-1", "answered_question_count=1", "correct_answer_count=1", "last_practiced_at=updated_at", "target_language='JA'" })
            await Reject($"UPDATE reading_passage_progress SET {assignment} WHERE id=75000", PostgresErrorCodes.CheckViolation);
        var user = User.Create(9000, "cascade@test.invalid", "C", "Test", null, now);
        var cascadeProfile = LearningProfile.Create(9001, user.Id, "ja", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, now);
        db.Users.Add(user); db.LearningProfiles.Add(cascadeProfile);
        db.ReadingPracticeSessions.Add(Session(90000, 91000, owner: cascadeProfile));
        db.ReadingPassageProgress.Add(ReadingPassageProgress.Create(95000, cascadeProfile, passage, language, now));
        await db.SaveChangesAsync();

        // Source corrections and deleted translations leave issued content fully usable.
        await Execute($"UPDATE reading_passages SET title='Edited', body='Edited paragraph.', is_published=false, version=version+1, updated_at='{now.AddMinutes(1):O}' WHERE id={passage.Id}");
        await Execute($"UPDATE reading_questions SET prompt='Edited?', correct_option_index=(correct_option_index+1)%cardinality(options), version=version+1, updated_at='{now.AddMinutes(1):O}' WHERE id={first.ReadingQuestionId}");
        await Execute($"DELETE FROM reading_passage_translations WHERE reading_passage_id={passage.Id}");
        await Execute($"DELETE FROM reading_question_translations WHERE reading_question_id={first.ReadingQuestionId}");
        DomainChecks.Complete(session, now.AddMinutes(2), incorrect: 1);
        Check.That(summary.RecordCompletedSession(session, now.AddMinutes(3)), "A completed snapshot contributes to progress.");
        await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        var saved = await db.ReadingPracticeSessions.Include(row => row.Items).SingleAsync(row => row.Id == 70000);
        summary = await db.ReadingPassageProgress.SingleAsync(row => row.Id == 75000);
        Check.That(saved.Status == ReadingPracticeSessionStatus.Completed && saved.ProgressRecordedAt == now.AddMinutes(3) && saved.Version == 7 &&
            saved.CorrectCount == 4 && saved.Body == passage.Body && saved.TranslatedBody == text.Body && saved.Items.Single(row => row.Id == first.Id).Explanation == translations[first.ReadingQuestionId].Explanation &&
            summary.CompletedSessionCount == 1 && summary.AnsweredQuestionCount == 5 && summary.CorrectAnswerCount == 4, "Stored history grades and displays its original snapshot after source edits/deletion of translations.");
        var sessionVersion = saved.Version; var progressVersion = summary.Version;
        Check.That(!summary.RecordCompletedSession(saved, now.AddMinutes(4)), "Persisted completion receipt makes retry a no-op.");
        await db.SaveChangesAsync();
        Check.That(saved.Version == sessionVersion && summary.Version == progressVersion, "Replay does not change either aggregate version.");
        foreach (var assignment in new[] { "answered_at=NULL", "selected_option_index=NULL", "selected_option_index=4", "version=3" })
            await Reject($"UPDATE reading_practice_session_items SET {assignment} WHERE id={first.Id}", PostgresErrorCodes.CheckViolation);
        foreach (var assignment in new[] { "ended_at=NULL", "progress_recorded_at=NULL", "progress_recorded_at=ended_at-interval '1 second'" })
            await Reject($"UPDATE reading_practice_sessions SET {assignment} WHERE id=70000", PostgresErrorCodes.CheckViolation);
        foreach (var assignment in new[] { "last_practiced_at=NULL", "last_practiced_at=updated_at+interval '1 second'", "correct_answer_count=answered_question_count+1", "answered_question_count=101", "completed_session_count=6" })
            await Reject($"UPDATE reading_passage_progress SET {assignment} WHERE id=75000", PostgresErrorCodes.CheckViolation);
        await TransactionChecks.RunAsync(database, now);

        // Delete a separate owner and verify the ownership cascade leaves the first owner's history intact.
        await db.Users.Where(row => row.Id == 9000).ExecuteDeleteAsync();
        Check.That(!await db.ReadingPracticeSessions.AnyAsync(row => row.Id == 90000) && !await db.ReadingPracticeSessionItems.AnyAsync(row => row.SessionId == 90000) &&
            !await db.ReadingPassageProgress.AnyAsync(row => row.Id == 95000) && await db.ReadingPracticeSessions.AnyAsync(row => row.Id == 70000), "Deleting an owner cascades only that owner's sessions/items/progress.");
        try { await migrator.MigrateAsync(previous); throw new InvalidOperationException("Expected a guarded Down rejection."); }
        catch (PostgresException error) when (error.SqlState == PostgresErrorCodes.RaiseException)
        { Check.That(await db.ReadingPracticeSessions.CountAsync() == 4, "Down refuses learner data atomically."); }
        await db.ReadingPracticeSessions.ExecuteDeleteAsync();
        try { await migrator.MigrateAsync(previous); throw new InvalidOperationException("Expected progress-only guarded Down rejection."); }
        catch (PostgresException error) when (error.SqlState == PostgresErrorCodes.RaiseException)
        { Check.That(await db.ReadingPassageProgress.CountAsync() == 1, "Down also protects a standalone progress row."); }
        await db.ReadingPassageProgress.ExecuteDeleteAsync();
        var beforeDown = await Fingerprint(connection, baselineTables);
        await migrator.MigrateAsync(previous);
        Check.That(beforeDown == await Fingerprint(connection, baselineTables) && await Scalar("SELECT count(*) FROM information_schema.tables WHERE table_schema='public' AND table_name IN ('reading_practice_sessions','reading_practice_session_items','reading_passage_progress')") == 0,
            "Empty Down removes only the module and leaves old tables/data intact.");
        Check.That(await Scalar("SELECT count(*) FROM pg_constraint WHERE conname IN ('ak_reading_passages_id_language','ak_reading_questions_id_passage')") == 0, "Down removes only the two added catalog scope keys.");
        await migrator.MigrateAsync(); await migrator.MigrateAsync();
        Check.That(!db.Database.HasPendingModelChanges() && await db.ReadingPracticeSessions.CountAsync() == 0 && await db.ReadingPassageProgress.CountAsync() == 0 && beforeDown == await Fingerprint(connection, baselineTables), "Reapply is deterministic and preserves existing data.");
    }

    private static async Task<IReadOnlyList<string>> ExistingTables(NpgsqlConnection connection)
    {
        var tables = new List<string>();
        await using (var command = new NpgsqlCommand("SELECT tablename FROM pg_tables WHERE schemaname='public' AND tablename NOT IN ('__ef_migrations_history','reading_practice_sessions','reading_practice_session_items','reading_passage_progress') ORDER BY tablename", connection))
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
