using Domain.ReadingPractice;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace ReadingPractice.Tests;

internal static class TransactionChecks
{
    internal static async Task RunAsync(string database, DateTimeOffset now)
    {
        // A multi-entity SaveChanges must roll back the final answer and receipt when its summary fails.
        await using (var failed = ModelChecks.Context(database))
        {
            var root = await failed.ReadingPracticeSessions.Include(row => row.Items).SingleAsync(row => row.Id == 70002);
            var progress = await failed.ReadingPassageProgress.SingleAsync(row => row.Id == 75000);
            DomainChecks.Complete(root, now.AddMinutes(4));
            progress.RecordCompletedSession(root, now.AddMinutes(5));
            typeof(Domain.LearningProgress.ReadingPassageProgress).GetProperty("CorrectAnswerCount")!.SetValue(progress, progress.AnsweredQuestionCount + 1);
            try { await failed.SaveChangesAsync(); throw new InvalidOperationException("Expected a check violation."); }
            catch (DbUpdateException error) when (error.InnerException is PostgresException { SqlState: PostgresErrorCodes.CheckViolation })
            { Check.That(true, "Invalid summary aborts the entire completion SaveChanges."); }
        }
        await AssertUnrecorded(database);
        await using (var rollback = ModelChecks.Context(database))
        await using (var transaction = await rollback.Database.BeginTransactionAsync())
        {
            var root = await rollback.ReadingPracticeSessions.Include(row => row.Items).SingleAsync(row => row.Id == 70002);
            var progress = await rollback.ReadingPassageProgress.SingleAsync(row => row.Id == 75000);
            DomainChecks.Complete(root, now.AddMinutes(4));
            progress.RecordCompletedSession(root, now.AddMinutes(5));
            await rollback.SaveChangesAsync();
            await transaction.RollbackAsync();
        }
        await AssertUnrecorded(database);

        await using (var left = ModelChecks.Context(database))
        await using (var right = ModelChecks.Context(database))
        {
            var a = await left.ReadingPracticeSessions.Include(row => row.Items).SingleAsync(row => row.Id == 70001);
            var b = await right.ReadingPracticeSessions.Include(row => row.Items).SingleAsync(row => row.Id == 70001);
            var first = a.Items.OrderBy(row => row.Position).First();
            var second = b.Items.OrderBy(row => row.Position).Skip(1).First();
            a.Answer(first.Id, first.CorrectOptionIndex, now.AddMinutes(4));
            b.Answer(second.Id, second.CorrectOptionIndex, now.AddMinutes(4));
            var results = await Task.WhenAll(Save(left), Save(right));
            Check.That(results.Count(result => result) == 1, "Two concurrent answers to the same session have one CAS winner.");
        }
        await using (var db = ModelChecks.Context(database))
        {
            var root = await db.ReadingPracticeSessions.Include(row => row.Items).SingleAsync(row => row.Id == 70001);
            Check.That(root.Version == 2 && root.AnsweredCount == 1 && root.Items.Count(row => row.Version == 2) == 1, "Losing root CAS rolls back its child answer.");
            root.Abandon(now.AddMinutes(5));
            await db.SaveChangesAsync();
            var abandoned = await db.ReadingPracticeSessions.AsNoTracking().SingleAsync(row => row.Id == root.Id);
            Check.That(abandoned.Status == ReadingPracticeSessionStatus.Abandoned && abandoned.EndedAt == now.AddMinutes(5), "Abandon state persists without changing progress.");
        }
        await using (var db = ModelChecks.Context(database))
        {
            var pending = await db.ReadingPracticeSessions.Include(row => row.Items).Where(row => row.Id == 70002 || row.Id == 70003).ToArrayAsync();
            foreach (var root in pending) DomainChecks.Complete(root, now.AddMinutes(root.Id == 70002 ? 6 : 7));
            await db.SaveChangesAsync();
        }
        long losingId;
        await using (var left = ModelChecks.Context(database))
        await using (var right = ModelChecks.Context(database))
        {
            var a = await left.ReadingPracticeSessions.Include(row => row.Items).SingleAsync(row => row.Id == 70002);
            var b = await right.ReadingPracticeSessions.Include(row => row.Items).SingleAsync(row => row.Id == 70003);
            var aProgress = await left.ReadingPassageProgress.SingleAsync(row => row.Id == 75000);
            var bProgress = await right.ReadingPassageProgress.SingleAsync(row => row.Id == 75000);
            aProgress.RecordCompletedSession(a, now.AddMinutes(8));
            bProgress.RecordCompletedSession(b, now.AddMinutes(8));
            var results = await Task.WhenAll(Save(left), Save(right));
            Check.That(results.Count(result => result) == 1, "Two sessions updating the same summary have one optimistic concurrency winner.");
            losingId = results[0] ? b.Id : a.Id;
        }
        await using (var retry = ModelChecks.Context(database))
        {
            var root = await retry.ReadingPracticeSessions.Include(row => row.Items).SingleAsync(row => row.Id == losingId);
            var progress = await retry.ReadingPassageProgress.SingleAsync(row => row.Id == 75000);
            Check.That(root.ProgressRecordedAt is null && root.Version == 6 && progress.CompletedSessionCount == 2, "Losing summary CAS rolls back its session receipt.");
            Check.That(progress.RecordCompletedSession(root, now.AddMinutes(9)), "Reloaded losing session can safely record once.");
            await retry.SaveChangesAsync();
        }
        await using (var verify = ModelChecks.Context(database))
        {
            var progress = await verify.ReadingPassageProgress.SingleAsync(row => row.Id == 75000);
            var replay = await verify.ReadingPracticeSessions.Include(row => row.Items).SingleAsync(row => row.Id == 70000);
            Check.That(progress.CompletedSessionCount == 3 && progress.AnsweredQuestionCount == 15 && progress.CorrectAnswerCount == 14 &&
                progress.LastPracticedAt == now.AddMinutes(7) && await verify.ReadingPracticeSessions.CountAsync(row => row.ProgressRecordedAt != null) == 3,
                "Concurrent completion followed by reload preserves every increment and latest practice time.");
            var oldVersion = progress.Version;
            Check.That(!progress.RecordCompletedSession(replay, now.AddMinutes(10)) && progress.Version == oldVersion, "Replaying an older session after newer sessions still cannot double count.");
        }
    }

    private static async Task<bool> Save(Infrastructure.Persistence.ApplicationDbContext db)
    {
        try { await db.SaveChangesAsync(); return true; }
        catch (DbUpdateConcurrencyException) { return false; }
    }

    private static async Task AssertUnrecorded(string database)
    {
        await using var verify = ModelChecks.Context(database);
        var root = await verify.ReadingPracticeSessions.Include(row => row.Items).SingleAsync(row => row.Id == 70002);
        var progress = await verify.ReadingPassageProgress.SingleAsync(row => row.Id == 75000);
        Check.That(root.Status == ReadingPracticeSessionStatus.InProgress && root.Version == 1 && root.AnsweredCount == 0 && root.ProgressRecordedAt is null &&
            progress.CompletedSessionCount == 1 && progress.Version == 2, "Rollback preserves root, all children, receipt and summary together.");
    }
}
