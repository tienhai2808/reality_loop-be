using System.Text.Json;
using Domain.LearningProfiles;
using Domain.LearningProgress;
using Domain.ListeningPractice;
using Domain.LearningTopics;
using Domain.Users;
using Domain.Vocabulary;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql;

namespace ListeningPractice.Tests;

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
            catch (PostgresException error) when (error.SqlState == state) { Check.That(true, "Database rejects invalid scope/state/data."); return; }
            throw new InvalidOperationException("Expected database rejection: " + sql);
        }
        if (await Scalar("SELECT count(*) FROM information_schema.tables WHERE table_schema = 'public'") != 0)
            throw new InvalidOperationException("Use an empty isolated test database.");
        var migrator = db.GetService<IMigrator>();
        const string previous = "20261206043018_AddLearningTopicPracticeAndProgress";
        await migrator.MigrateAsync(previous);
        // Simulate a completed audio initializer in this isolated DB; no network or R2 dependency.
        await Execute("UPDATE vocabulary_entries SET audio_url = 'https://audio.test.invalid/' || id || '.mp3' WHERE id IN (SELECT vocabulary_entry_id FROM learning_topic_items)");
        var oldWords = JsonSerializer.Serialize(await db.VocabularyEntries.AsNoTracking().OrderBy(row => row.Id).ToArrayAsync());
        var oldItems = JsonSerializer.Serialize(await db.LearningTopicItems.AsNoTracking().OrderBy(row => row.Id).ToArrayAsync());
        var now = DomainChecks.Now.ToUniversalTime();
        db.Users.AddRange(User.Create(61000, "practice-a@test.invalid", "A", "Test", null, now), User.Create(62000, "practice-b@test.invalid", "B", "Test", null, now));
        var jaProfile = LearningProfile.Create(61001, 61000, "ja", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, now);
        var deProfile = LearningProfile.Create(61002, 61000, "de", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, now);
        var otherProfile = LearningProfile.Create(62001, 62000, "ja", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, now);
        db.LearningProfiles.AddRange(jaProfile, deProfile, otherProfile);
        await db.SaveChangesAsync();
        await migrator.MigrateAsync();
        Check.That(!db.Database.HasPendingModelChanges() && await db.ListeningPracticeSessions.CountAsync() == 0 &&
            await db.ListeningPracticeSessionItems.CountAsync() == 0 && await db.ListeningTopicProgress.CountAsync() == 0,
            "Upgrade creates three empty personal tables without inventing learner progress.");
        Check.That(await db.Users.CountAsync() == 2 && await db.LearningProfiles.CountAsync() == 3 &&
            oldWords == JsonSerializer.Serialize(await db.VocabularyEntries.AsNoTracking().OrderBy(row => row.Id).ToArrayAsync()) &&
            oldItems == JsonSerializer.Serialize(await db.LearningTopicItems.AsNoTracking().OrderBy(row => row.Id).ToArrayAsync()), "Upgrade preserves catalog data and existing user profiles.");
        db.ChangeTracker.Clear();
        var languages = await db.Languages.AsNoTracking().ToDictionaryAsync(row => row.Id);
        var topics = await db.LearningTopics.AsNoTracking().ToArrayAsync();
        var jaTopic = topics.Single(row => languages[row.LanguageId].Code == "ja" && row.Code == "numbers");
        var deTopic = topics.Single(row => languages[row.LanguageId].Code == "de" && row.Code == "numbers");
        var jaCalendar = topics.Single(row => languages[row.LanguageId].Code == "ja" && row.Code == "calendar");
        var catalog = await db.LearningTopicItems.AsNoTracking().ToArrayAsync();
        var words = await db.VocabularyEntries.AsNoTracking().ToDictionaryAsync(row => row.Id);
        foreach (var topic in topics)
        {
            var profile = languages[topic.LanguageId].Code == "ja" ? jaProfile : deProfile;
            var questions = catalog.Where(item => item.LearningTopicId == topic.Id).OrderBy(item => item.SortOrder).Take(10)
                .Select((item, index) => ListeningPracticeQuestion.Create(900000 + index, topic, item, words[item.VocabularyEntryId],
                    languages[topic.LanguageId], ["test-wrong", item.DisplayText])).ToArray();
            var issued = ListeningPracticeSession.Create(900100, Guid.NewGuid(), profile, topic, languages[topic.LanguageId], questions, now);
            Check.That(issued.Items.Count == 10 && issued.Items.All(item => !string.IsNullOrWhiteSpace(item.AudioUrl)),
                "All seven seeded topics in both languages support audio-backed question snapshots.");
        }
        ListeningPracticeSession Create(long id, LearningProfile? profile = null, LearningTopic? topic = null,
            DateTimeOffset? at = null, Guid? request = null)
        {
            var selectedTopic = topic ?? jaTopic;
            var questions = catalog.Where(row => row.LearningTopicId == selectedTopic.Id).OrderBy(row => row.SortOrder).Take(5)
                .Select((item, index) => ListeningPracticeQuestion.Create(id + 100 + index, selectedTopic, item, words[item.VocabularyEntryId], languages[selectedTopic.LanguageId],
                    ["wrong-a", item.DisplayText, "wrong-b", "wrong-c"])).ToArray();
            return ListeningPracticeSession.Create(id, request ?? Guid.NewGuid(), profile ?? jaProfile, selectedTopic,
                languages[selectedTopic.LanguageId], questions, at ?? now);
        }
        var session = Create(70000);
        var progress = ListeningTopicProgress.Create(75000, jaProfile, jaTopic, languages[jaTopic.LanguageId], now);
        db.ListeningPracticeSessions.Add(session);
        db.ListeningTopicProgress.Add(progress);
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        session = await db.ListeningPracticeSessions.Include(row => row.Items).SingleAsync(row => row.Id == 70000);
        progress = await db.ListeningTopicProgress.SingleAsync(row => row.Id == 75000);
        Check.That(session.Items.Count == 5 && session.Items.First().Options.Length == 4 && session.Status == ListeningPracticeSessionStatus.InProgress,
            "EF roundtrip materializes the aggregate's private collection and snapshot arrays.");
        var first = session.Items.OrderBy(row => row.Position).First();
        var originalAnswer = first.DisplayText;
        var originalTerm = first.Term;
        var originalAudio = first.AudioUrl;
        var originalEntry = words[first.VocabularyEntryId];
        await Execute($"UPDATE vocabulary_entries SET term = 'edited-source', reading = 'edited-reading', audio_url = 'https://audio.test.invalid/changed.mp3', is_published = FALSE, version = version + 1, updated_at = '{now.AddMinutes(1):O}' WHERE id = {first.VocabularyEntryId}");
        DomainChecks.Complete(session, now.AddMinutes(2), incorrect: 1);
        Check.That(progress.RecordCompletedSession(session, now.AddMinutes(3)), "Completed sessions contribute to the tracked summary.");
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        var saved = await db.ListeningPracticeSessions.Include(row => row.Items).SingleAsync(row => row.Id == 70000);
        var summary = await db.ListeningTopicProgress.SingleAsync(row => row.Id == 75000);
        Check.That(saved.Status == ListeningPracticeSessionStatus.Completed && saved.ProgressRecordedAt.HasValue && saved.Version == 7 &&
            saved.Items.Single(row => row.Id == first.Id).Term == originalTerm && saved.Items.Single(row => row.Id == first.Id).DisplayText == originalAnswer &&
            saved.Items.Single(row => row.Id == first.Id).AudioUrl == originalAudio && saved.CorrectCount == 4 && summary.CompletedSessionCount == 1 && summary.CorrectAnswerCount == 4,
            "Grading uses persisted snapshots even after a live source is edited and unpublished.");
        var beforeVersion = saved.Version; var summaryVersion = summary.Version;
        Check.That(!summary.RecordCompletedSession(saved, now.AddMinutes(4)), "A persisted completion receipt prevents a duplicate aggregate update.");
        await db.SaveChangesAsync();
        Check.That(saved.Version == beforeVersion && summary.Version == summaryVersion, "Retry performs no version update.");

        var childId = first.Id;
        foreach (var assignment in new[] { "version = 0", "topic_version = 0", "question_count = 4", "status = 'Unknown'", "explanation_language = 'VI'", "request_id = '00000000-0000-0000-0000-000000000000'", "ended_at = NULL", "progress_recorded_at = NULL", "updated_at = created_at - interval '1 second'" })
            await Reject($"UPDATE listening_practice_sessions SET {assignment} WHERE id = 70000", PostgresErrorCodes.CheckViolation);
        foreach (var assignment in new[] { "topic_item_version = 0", "vocabulary_version = 0", "position = 10", "display_text = ' '", "reading = ' '", "audio_url = 'http://audio.test.invalid/a.mp3'", "audio_url = '/a.mp3'", "audio_url = 'https://user@audio.test.invalid/a.mp3'", "audio_url = 'https://audio.test.invalid/a.mp3#fragment'", "audio_url = 'https://audio.test.invalid/a b.mp3'",
            "options = ARRAY['x','X']", "options = ARRAY['x',NULL]", "options = ARRAY[['a','b'],['c','d']]", "options = '[0:1]={a,b}'::varchar[]",
            "options = ARRAY['wrong-a','wrong-b']", "options = ARRAY[display_text,display_text || 'x',display_text || 'y'], correct_option_index = 1",
            "selected_option_index = 9", "answered_at = NULL", "version = 3", "correct_option_index = -1" })
            await Reject($"UPDATE listening_practice_session_items SET {assignment} WHERE id = {childId}", PostgresErrorCodes.CheckViolation);
        await Reject($"UPDATE listening_practice_session_items SET audio_url = NULL WHERE id = {childId}", PostgresErrorCodes.NotNullViolation);
        await Reject($"UPDATE listening_practice_session_items SET audio_url = 'https://audio.test.invalid/' || chr(92) || 'x.mp3' WHERE id = {childId}", PostgresErrorCodes.CheckViolation);
        foreach (var assignment in new[] { "version = 0", "completed_session_count = -1", "correct_answer_count = answered_question_count + 1", "answered_question_count = 4", "last_practiced_at = NULL", "last_practiced_at = updated_at + interval '1 second'", "target_language = 'JA'" })
            await Reject($"UPDATE listening_topic_progress SET {assignment} WHERE id = 75000", PostgresErrorCodes.CheckViolation);
        await Reject($"UPDATE listening_practice_session_items SET display_text = repeat('x',201) WHERE id = {childId}", PostgresErrorCodes.StringDataRightTruncation);
        await Reject($"UPDATE listening_practice_sessions SET learning_profile_id = {deProfile.Id} WHERE id = 70000", PostgresErrorCodes.ForeignKeyViolation);
        await Reject($"UPDATE listening_practice_sessions SET target_language = 'de' WHERE id = 70000", PostgresErrorCodes.ForeignKeyViolation);
        await Reject($"UPDATE listening_topic_progress SET learning_topic_id = {deTopic.Id} WHERE id = 75000", PostgresErrorCodes.ForeignKeyViolation);
        await Reject($"UPDATE listening_practice_session_items SET learning_topic_id = {jaCalendar.Id} WHERE id = {childId}", PostgresErrorCodes.ForeignKeyViolation);
        var unrelated = catalog.First(row => row.LearningTopicId == jaCalendar.Id);
        await Reject($"UPDATE listening_practice_session_items SET learning_topic_item_id = {unrelated.Id}, vocabulary_entry_id = {unrelated.VocabularyEntryId} WHERE id = {childId}", PostgresErrorCodes.ForeignKeyViolation);
        await Reject($"DELETE FROM learning_topic_items WHERE id = {first.LearningTopicItemId}", PostgresErrorCodes.ForeignKeyViolation);
        await Reject($"DELETE FROM learning_topics WHERE id = {jaTopic.Id}", PostgresErrorCodes.ForeignKeyViolation);
        await Reject($"DELETE FROM vocabulary_entries WHERE id = {first.VocabularyEntryId}", PostgresErrorCodes.ForeignKeyViolation);
        // Even a malformed catalog link cannot introduce a foreign-language word into a session.
        var germanWord = catalog.First(row => row.LearningTopicId == deTopic.Id).VocabularyEntryId;
        await Execute($"INSERT INTO learning_topic_items(id,learning_topic_id,vocabulary_entry_id,display_text,accepted_answers,sort_order,version,created_at,updated_at) VALUES(987650,{jaTopic.Id},{germanWord},'Malformed source',ARRAY[]::varchar[],999,1,'{now:O}','{now:O}')");
        await Reject($"UPDATE listening_practice_session_items SET learning_topic_item_id = 987650, vocabulary_entry_id = {germanWord} WHERE id = {childId}", PostgresErrorCodes.ForeignKeyViolation);
        await Execute("DELETE FROM learning_topic_items WHERE id = 987650");
        await Reject("INSERT INTO listening_topic_progress(id,learning_profile_id,learning_topic_id,language_id,target_language,completed_session_count,answered_question_count,correct_answer_count,last_practiced_at,version,created_at,updated_at) SELECT 75001, learning_profile_id, learning_topic_id, language_id, target_language, completed_session_count, answered_question_count, correct_answer_count, last_practiced_at, version, created_at, updated_at FROM listening_topic_progress WHERE id = 75000", PostgresErrorCodes.UniqueViolation);
        // Explicit columns keep these structural tests independent of the physical table column order.
        await Reject("INSERT INTO listening_practice_sessions(id,request_id,learning_profile_id,learning_topic_id,language_id,target_language,explanation_language,topic_version,question_count,status,ended_at,progress_recorded_at,version,created_at,updated_at) SELECT 70001,request_id,learning_profile_id,learning_topic_id,language_id,target_language,explanation_language,topic_version,question_count,status,ended_at,progress_recorded_at,version,created_at,updated_at FROM listening_practice_sessions WHERE id=70000", PostgresErrorCodes.UniqueViolation);

        // Restore the live source for new practice; the old session still retains version-one content.
        db.ChangeTracker.Clear();
        var liveWord = await db.VocabularyEntries.SingleAsync(row => row.Id == first.VocabularyEntryId);
        liveWord.Update(originalEntry.Term, originalEntry.Reading, originalEntry.AudioUrl, true, originalEntry.SortOrder, now.AddMinutes(5));
        await db.SaveChangesAsync(); words[liveWord.Id] = liveWord;
        db.ChangeTracker.Clear();
        db.ListeningPracticeSessions.Add(Create(70200, at: now.AddMinutes(6)));
        await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        // Competing answers must roll back the losing child update along with the stale root version.
        await using (var left = ModelChecks.Context(database))
        await using (var right = ModelChecks.Context(database))
        {
            var a = await left.ListeningPracticeSessions.Include(row => row.Items).SingleAsync(row => row.Id == 70200);
            var b = await right.ListeningPracticeSessions.Include(row => row.Items).SingleAsync(row => row.Id == 70200);
            a.Answer(a.Items.ElementAt(0).Id, 1, now.AddMinutes(7));
            b.Answer(b.Items.ElementAt(1).Id, 1, now.AddMinutes(7));
            async Task<bool> Save(ApplicationDbContext context)
            {
                try { await context.SaveChangesAsync(); return true; }
                catch (DbUpdateConcurrencyException) { return false; }
            }
            var results = await Task.WhenAll(Save(left), Save(right));
            Check.That(results.Count(result => result) == 1, "Competing session updates have one optimistic-concurrency winner.");
        }
        var raced = await db.ListeningPracticeSessions.AsNoTracking().Include(row => row.Items).SingleAsync(row => row.Id == 70200);
        Check.That(raced.Version == 2 && raced.AnsweredCount == 1, "A stale root write cannot leave a second answered child behind.");
        var aSession = Create(70400, at: now.AddMinutes(8)); var bSession = Create(70600, at: now.AddMinutes(8));
        DomainChecks.Complete(aSession, now.AddMinutes(9)); DomainChecks.Complete(bSession, now.AddMinutes(9), incorrect: 2);
        db.ListeningPracticeSessions.AddRange(aSession, bSession); await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        await using (var left = ModelChecks.Context(database))
        await using (var right = ModelChecks.Context(database))
        {
            var pa = await left.ListeningTopicProgress.SingleAsync(row => row.Id == 75000);
            var pb = await right.ListeningTopicProgress.SingleAsync(row => row.Id == 75000);
            var sa = await left.ListeningPracticeSessions.Include(row => row.Items).SingleAsync(row => row.Id == 70400);
            var sb = await right.ListeningPracticeSessions.Include(row => row.Items).SingleAsync(row => row.Id == 70600);
            pa.RecordCompletedSession(sa, now.AddMinutes(10)); pb.RecordCompletedSession(sb, now.AddMinutes(10));
            async Task<bool> Save(ApplicationDbContext context)
            {
                try { await context.SaveChangesAsync(); return true; }
                catch (DbUpdateConcurrencyException) { return false; }
            }
            var results = await Task.WhenAll(Save(left), Save(right));
            Check.That(results.Count(result => result) == 1, "Competing progress updates have one winner.");
        }
        db.ChangeTracker.Clear();
        Check.That(await db.ListeningPracticeSessions.CountAsync(row => (row.Id == 70400 || row.Id == 70600) && row.ProgressRecordedAt != null) == 1 &&
            (await db.ListeningTopicProgress.SingleAsync(row => row.Id == 75000)).CompletedSessionCount == 2,
            "The losing transaction rolls back its completion receipt; summary and receipts stay aligned.");
        db.ChangeTracker.Clear();
        var retry = await db.ListeningPracticeSessions.Include(row => row.Items).SingleAsync(row => (row.Id == 70400 || row.Id == 70600) && row.ProgressRecordedAt == null);
        var retryProgress = await db.ListeningTopicProgress.SingleAsync(row => row.Id == 75000);
        retryProgress.RecordCompletedSession(retry, now.AddMinutes(11)); await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        Check.That((await db.ListeningTopicProgress.SingleAsync(row => row.Id == 75000)).CompletedSessionCount == 3,
            "Reloading and retrying the losing completion counts it once.");

        var other = Create(70800, otherProfile, at: now.AddMinutes(12), request: saved.RequestId);
        db.ListeningPracticeSessions.Add(other);
        db.ListeningTopicProgress.Add(ListeningTopicProgress.Create(75010, otherProfile, jaTopic, languages[jaTopic.LanguageId], now.AddMinutes(12)));
        db.ListeningPracticeSessions.Add(Create(71000, deProfile, deTopic, now.AddMinutes(12)));
        await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        Check.That(await db.ListeningPracticeSessions.AnyAsync(row => row.Id == 70800), "Creation request IDs are scoped per profile.");
        await db.Users.Where(user => user.Id == 62000).ExecuteDeleteAsync();
        Check.That(!await db.ListeningPracticeSessions.AnyAsync(row => row.LearningProfileId == 62001) &&
            !await db.ListeningTopicProgress.AnyAsync(row => row.LearningProfileId == 62001) &&
            !await db.ListeningPracticeSessionItems.AnyAsync(row => row.SessionId == 70800), "User/profile cascades remove only the owner's practice and progress.");
        try
        {
            await migrator.MigrateAsync(previous);
            throw new InvalidOperationException("Populated practice history must block destructive schema rollback.");
        }
        catch (PostgresException error) when (error.SqlState == PostgresErrorCodes.RaiseException)
        { Check.That(true, "Down refuses to erase private practice data."); }
        Check.That(await db.ListeningPracticeSessions.AnyAsync(row => row.Id == 70000) && await db.ListeningTopicProgress.AnyAsync(row => row.Id == 75000), "Rejected rollback preserves private rows and schema.");
        await db.Users.Where(user => user.Id == 61000).ExecuteDeleteAsync();
        Check.That(await db.ListeningPracticeSessions.CountAsync() == 0 && await db.ListeningPracticeSessionItems.CountAsync() == 0 && await db.ListeningTopicProgress.CountAsync() == 0 &&
            await db.LearningTopics.CountAsync() == 14 && await db.VocabularyEntries.CountAsync() == 1300, "Full owner cascade preserves shared catalogs.");
        await migrator.MigrateAsync(previous);
        Check.That(await Scalar("SELECT count(*) FROM information_schema.tables WHERE table_name IN ('listening_practice_sessions','listening_practice_session_items','listening_topic_progress')") == 0 &&
            await db.LearningTopicItems.CountAsync() == 1000, "Empty-module Down removes only the new schema and ownership keys.");
        await migrator.MigrateAsync(); await migrator.MigrateAsync();
        Check.That(await db.ListeningPracticeSessions.CountAsync() == 0 && await db.ListeningTopicProgress.CountAsync() == 0 &&
            !db.Database.HasPendingModelChanges(), "Repeated Up restores deterministic empty personal tables.");
    }
}
