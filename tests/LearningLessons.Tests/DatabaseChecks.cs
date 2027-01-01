using Domain.Curriculum;
using Domain.LearningLessons;
using Domain.LearningProfiles;
using Domain.LearningProgress;
using Domain.Users;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql;

namespace LearningLessons.Tests;

internal static class DatabaseChecks
{
    internal static async Task Run(string database)
    {
        const string previous = "20261231032221_SeedIntroductoryCurriculum";
        await using var db = ModelChecks.Context(database);
        await using var connection = new NpgsqlConnection(database); await connection.OpenAsync();
        async Task<long> Scalar(string sql) { await using var c = new NpgsqlCommand(sql, connection); return Convert.ToInt64(await c.ExecuteScalarAsync()); }
        async Task Execute(string sql) { await using var c = new NpgsqlCommand(sql, connection); await c.ExecuteNonQueryAsync(); }
        async Task Reject(string sql, string state = PostgresErrorCodes.CheckViolation)
        {
            try { await Execute(sql); } catch (PostgresException e) when (e.SqlState == state) { Check.That(true, "DB rejects invalid state, ownership, source or duplicate receipt."); return; }
            throw new InvalidOperationException("Expected rejection: " + sql);
        }
        if (await Scalar("SELECT count(*) FROM pg_tables WHERE schemaname='public'") != 0) throw new InvalidOperationException("Use an empty lesson_tests DB.");
        var migrator = db.GetService<IMigrator>(); await migrator.MigrateAsync(previous);
        var f = new Fixture(); var now = Fixture.Now.AddMinutes(5);
        var results = Enum.GetValues<LearningActivityKind>().Where(IsPractice).Select(kind => f.Practice(kind, 80000 + (int)kind * 1000)).ToArray();
        var other = LearningProfile.Create(77001, 77000, "es", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, Fixture.Now);
        db.Users.AddRange(User.Create(70000, "lesson-a@test.invalid", "A", "Test", null, Fixture.Now.ToUniversalTime()), User.Create(77000, "lesson-b@test.invalid", "B", "Test", null, Fixture.Now.ToUniversalTime()));
        db.LearningProfiles.AddRange(f.Profile, other); db.AddRange(f.Content); db.AddRange(results.Select(row => row.Result));
        await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        var baselineTables = await Tables(connection); var original = await Fingerprint(connection, baselineTables);
        await migrator.MigrateAsync(); await migrator.MigrateAsync();
        Check.That(original == await Fingerprint(connection, baselineTables), "Up/reapply preserves every existing seed, profile, audio and completed module result byte-for-byte.");
        Check.That(await Scalar("SELECT count(*) FROM pg_constraint WHERE conrelid='learning_lesson_session_items'::regclass AND contype='f' AND condeferrable AND condeferred") == 7,
            "All seven result ownership FKs are deferred until commit to support profile cascade.");
        Check.That(!await db.LearningLessonSessions.AnyAsync() && !await db.LearningLessonProgress.AnyAsync(), "No learner history is seeded.");
        var session = f.Session(); db.Add(session); await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        var first = session.Items.First();
        foreach (var assignment in new[] { "version=0", "source_version=0", "activity_version=0", "position=-1", "position=100", "activity_code='bad_code'", "related_source_version=1", "template_id=70033", "updated_at=created_at-interval '1 second'", "evidence_version=1", "completed_at=created_at", "kind='Unknown'" })
            await Reject($"UPDATE learning_lesson_session_items SET {assignment} WHERE id={first.Id}");
        foreach (var assignment in new[] { "version=0", "lesson_version=0", "unit_version=0", "course_version=0", "content_revision='bad'", "activity_count=0", "status='Unknown'", "status='Completed'", "request_id='00000000-0000-0000-0000-000000000000'", "title=' '", "explanation_language='VI'", "translation_version=0", "updated_at=created_at-interval '1 second'" })
            await Reject($"UPDATE learning_lesson_sessions SET {assignment} WHERE id={session.Id}");
        await Reject($"UPDATE learning_lesson_session_items SET learning_profile_id={other.Id} WHERE id={first.Id}", PostgresErrorCodes.ForeignKeyViolation);
        await Reject($"UPDATE learning_lesson_session_items SET learning_lesson_activity_id=999999 WHERE id={first.Id}", PostgresErrorCodes.ForeignKeyViolation);
        await Reject($"DELETE FROM learning_lesson_activities WHERE id={first.LearningLessonActivityId}", PostgresErrorCodes.ForeignKeyViolation);
        await using (var duplicate = ModelChecks.Context(database))
        {
            duplicate.Add(One(f, 180000, LearningActivityKind.WritingSystemStudy));
            await RejectSave(duplicate, PostgresErrorCodes.UniqueViolation);
        }
        Check.That(await db.LearningLessonSessions.CountAsync() == 1, "A duplicate active attempt rolls back its entire item batch.");
        session = await db.LearningLessonSessions.Include(row => row.Items).SingleAsync(row => row.Id == session.Id);
        foreach (var item in session.Items.OrderBy(row => row.Position))
        {
            if (IsPractice(item.Kind)) session.CompletePractice(item.Id, results.Single(row => row.Evidence.Kind == item.Kind).Evidence, now.AddSeconds(item.Position));
            else session.AcknowledgeStudy(item.Id, now.AddSeconds(item.Position));
        }
        var progress = f.Progress(); db.Add(progress); progress.RecordCompletedSession(session, now.AddMinutes(1));
        await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        var saved = await db.LearningLessonSessions.AsNoTracking().Include(row => row.Items).SingleAsync(row => row.Id == session.Id);
        Check.That(saved.Status == LearningLessonSessionStatus.Completed && saved.Items.All(row => row.CompletedAt.HasValue) && saved.ProgressRecordedAt.HasValue &&
            saved.ContentRevision == session.ContentRevision && saved.Title == f.Translation.Title && saved.Items.All(row => row.CreatedAt.Offset == TimeSpan.Zero),
            "EF persists private collections, source editions, all typed results, translation snapshots and completion receipt.");
        var summary = await db.LearningLessonProgress.AsNoTracking().SingleAsync();
        Check.That(summary.CompletedSessionCount == 1 && summary.LastCompletedContentRevision == saved.ContentRevision, "Progress and receipt commit together.");
        foreach (var assignment in new[] { "completed_session_count=-1", "completed_session_count=0", "last_completed_lesson_version=0", "last_completed_content_revision='bad'", "first_completed_at=last_completed_at+interval '1 second'", "last_completed_at=updated_at+interval '1 second'" })
            await Reject($"UPDATE learning_lesson_progress SET {assignment} WHERE id={summary.Id}");
        var foreign = f.Practice(LearningActivityKind.WritingSystemPractice, 150000, other);
        db.Add(foreign.Result); await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        var writing = saved.Items.Single(row => row.Kind == LearningActivityKind.WritingSystemPractice);
        await Reject($"UPDATE learning_lesson_session_items SET writing_practice_session_id=150000 WHERE id={writing.Id}", PostgresErrorCodes.ForeignKeyViolation);
        foreach (var evidence in results)
        {
            var item = saved.Items.Single(row => row.Kind == evidence.Evidence.Kind);
            var table = evidence.Evidence.Kind switch
            {
                LearningActivityKind.WritingSystemPractice => "writing_system_practice_sessions",
                LearningActivityKind.HandwritingPractice => "handwriting_practice_attempts",
                LearningActivityKind.GrammarPractice => "grammar_practice_sessions",
                LearningActivityKind.LearningTopicPractice => "learning_topic_practice_sessions",
                LearningActivityKind.ListeningPractice => "listening_practice_sessions",
                _ => "reading_practice_sessions"
            };
            await Reject($"DELETE FROM {table} WHERE id={evidence.Evidence.Id}", PostgresErrorCodes.ForeignKeyViolation);
            var duplicate = One(f, 200000 + item.Position * 1000, item.Kind);
            duplicate.CompletePractice(duplicate.Items.Single().Id, evidence.Evidence, now.AddMinutes(2));
            await using var writer = ModelChecks.Context(database); writer.Add(duplicate);
            await RejectSave(writer, PostgresErrorCodes.UniqueViolation);
            Check.That(!await db.LearningLessonSessions.AnyAsync(row => row.Id == duplicate.Id), "Reusing a module result cannot create a second credited lesson.");
        }
        await ConcurrentCompletion(database, f, now.AddMinutes(3));
        await TransactionRollback(database, f, now.AddMinutes(4));
        var allTables = await Tables(connection, history: true); var fingerprint = await Fingerprint(connection, allTables);
        try { await migrator.MigrateAsync(previous); throw new InvalidOperationException("Expected learner-data rollback protection."); }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.RaiseException)
        { Check.That(fingerprint == await Fingerprint(connection, allTables), "Down protects all personal rows and migration history atomically."); }
        await db.LearningProfiles.Where(row => row.Id == f.Profile.Id).ExecuteDeleteAsync();
        Check.That(!await db.LearningLessonSessions.AnyAsync() && !await db.LearningLessonSessionItems.AnyAsync() && !await db.LearningLessonProgress.AnyAsync() &&
            await db.LearningProfiles.AnyAsync(row => row.Id == other.Id) && await db.WritingSystemPracticeSessions.AnyAsync(row => row.Id == 150000),
            "Deleting one profile cascades its lesson/proof history while preserving another user's profile and results.");
        var beforeDown = await Fingerprint(connection, baselineTables);
        await migrator.MigrateAsync(previous);
        Check.That(beforeDown == await Fingerprint(connection, baselineTables) && await Scalar("SELECT count(*) FROM pg_tables WHERE schemaname='public' AND tablename IN ('learning_lesson_sessions','learning_lesson_session_items','learning_lesson_progress')") == 0,
            "Empty Down removes only new tables and their scoped keys, preserving the old schema's data.");
        await migrator.MigrateAsync(); await migrator.MigrateAsync();
        Check.That(beforeDown == await Fingerprint(connection, baselineTables) && !db.Database.HasPendingModelChanges(), "Reapply preserves every earlier table and agrees with the model.");
    }

    private static bool IsPractice(LearningActivityKind kind) => kind is LearningActivityKind.WritingSystemPractice or LearningActivityKind.HandwritingPractice
        or LearningActivityKind.GrammarPractice or LearningActivityKind.LearningTopicPractice or LearningActivityKind.ListeningPractice or LearningActivityKind.ReadingPractice;
    private static LearningLessonSession One(Fixture f, long id, LearningActivityKind kind)
    {
        var snapshot = LearningLessonActivitySnapshot.Create(id + 1, f.Activities[(int)kind], f.Sources[(int)kind], kind == LearningActivityKind.HandwritingPractice ? f.Template : null);
        return f.Session(id, [snapshot]);
    }
    private static async Task RejectSave(ApplicationDbContext db, string state)
    {
        try { await db.SaveChangesAsync(); } catch (DbUpdateException e) when (e.InnerException is PostgresException pg && pg.SqlState == state)
        { Check.That(true, "EF save rejects an invalid batch atomically."); return; }
        throw new InvalidOperationException("Expected EF save rejection.");
    }
    private static async Task ConcurrentCompletion(string database, Fixture f, DateTimeOffset now)
    {
        var pending = One(f, 250000, LearningActivityKind.WritingSystemStudy);
        await using (var setup = ModelChecks.Context(database)) { setup.Add(pending); await setup.SaveChangesAsync(); }
        await using var left = ModelChecks.Context(database); await using var right = ModelChecks.Context(database);
        var a = await left.LearningLessonSessions.Include(row => row.Items).SingleAsync(row => row.Id == pending.Id);
        var b = await right.LearningLessonSessions.Include(row => row.Items).SingleAsync(row => row.Id == pending.Id);
        var pa = await left.LearningLessonProgress.SingleAsync(); var pb = await right.LearningLessonProgress.SingleAsync();
        a.AcknowledgeStudy(a.Items.Single().Id, now); b.AcknowledgeStudy(b.Items.Single().Id, now);
        pa.RecordCompletedSession(a, now); pb.RecordCompletedSession(b, now);
        async Task<bool> Save(ApplicationDbContext context) { try { await context.SaveChangesAsync(); return true; } catch (DbUpdateConcurrencyException) { return false; } }
        var results = await Task.WhenAll(Save(left), Save(right));
        await using var verify = ModelChecks.Context(database);
        Check.That(results.Count(row => row) == 1 && (await verify.LearningLessonProgress.SingleAsync()).CompletedSessionCount == 2 &&
            (await verify.LearningLessonSessions.SingleAsync(row => row.Id == pending.Id)).ProgressRecordedAt.HasValue,
            "Concurrent completion/receipt/aggregate updates have one winner and no double count.");
    }
    private static async Task TransactionRollback(string database, Fixture f, DateTimeOffset now)
    {
        var session = One(f, 260000, LearningActivityKind.WritingSystemStudy); session.AcknowledgeStudy(session.Items.Single().Id, now);
        await using (var setup = ModelChecks.Context(database)) { setup.Add(session); await setup.SaveChangesAsync(); }
        await using (var failed = ModelChecks.Context(database))
        await using (var transaction = await failed.Database.BeginTransactionAsync())
        {
            var attempt = await failed.LearningLessonSessions.Include(row => row.Items).SingleAsync(row => row.Id == session.Id);
            var progress = await failed.LearningLessonProgress.SingleAsync(); progress.RecordCompletedSession(attempt, now.AddSeconds(1));
            await failed.SaveChangesAsync();
            try { await failed.Database.ExecuteSqlRawAsync("UPDATE learning_lesson_progress SET completed_session_count=-1"); throw new InvalidOperationException("Expected failure."); }
            catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.CheckViolation) { await transaction.RollbackAsync(); }
        }
        await using var verify = ModelChecks.Context(database);
        Check.That((await verify.LearningLessonProgress.SingleAsync()).CompletedSessionCount == 2 &&
            (await verify.LearningLessonSessions.SingleAsync(row => row.Id == session.Id)).ProgressRecordedAt is null,
            "A later failure rolls back both the receipt and aggregate count in the same transaction.");
    }
    private static async Task<List<string>> Tables(NpgsqlConnection connection, bool history = false)
    {
        var tables = new List<string>(); await using var c = new NpgsqlCommand("SELECT tablename FROM pg_tables WHERE schemaname='public' ORDER BY tablename", connection);
        await using var reader = await c.ExecuteReaderAsync(); while (await reader.ReadAsync()) if (history || reader.GetString(0) != "__ef_migrations_history") tables.Add(reader.GetString(0)); return tables;
    }
    private static async Task<string> Fingerprint(NpgsqlConnection connection, IReadOnlyList<string> tables)
    {
        using var identifiers = new NpgsqlCommandBuilder(); var hashes = new List<string>();
        foreach (var table in tables)
        {
            await using var c = new NpgsqlCommand($"SELECT md5(COALESCE(jsonb_agg(to_jsonb(t) ORDER BY to_jsonb(t)::text)::text,'')) FROM {identifiers.QuoteIdentifier(table)} AS t", connection);
            hashes.Add(table + "=" + (string)(await c.ExecuteScalarAsync())!);
        }
        return string.Join('|', hashes);
    }
}
