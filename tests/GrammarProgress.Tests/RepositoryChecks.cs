using System.Diagnostics;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.LearningProgress;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace GrammarProgress.Tests;

internal static class RepositoryChecks
{
    public static async Task RunAsync(IServiceProvider services, string database, long pointId, long racePointId)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var repository = scope.ServiceProvider.GetRequiredService<IGrammarPointProgressRepository>();
        var ids = scope.ServiceProvider.GetRequiredService<IIdGenerator>();
        var now = services.GetRequiredService<TestClock>().GetUtcNow();
        var context = (await repository.FindContextAsync(21000, 21001, pointId, default))!;
        var progress = GrammarPointProgress.Create(ids.NewId(), context.Profile, context.Point, context.Language, now);
        await Check.ThrowsAsync<ConflictException>(() => repository.SaveAsync(22000, progress, 0, default), "Create rechecks ownership at the write.");
        Check.That(!await db.GrammarPointProgress.AnyAsync(row => row.Id == progress.Id), "Forbidden create writes no row.");
        await repository.SaveAsync(21000, progress, 0, default);
        var staleNoOp = (await repository.FindContextAsync(21000, 21001, pointId, default))!.Progress!;
        var winner = (await repository.FindContextAsync(21000, 21001, pointId, default))!.Progress!;
        winner.RecordStudy(now.AddMinutes(1));
        await repository.SaveAsync(21000, winner, 1, default);
        await Check.ThrowsAsync<ConflictException>(() => repository.SaveAsync(21000, staleNoOp, 1, default),
            "A stale no-op is rejected by the storage version check.");
        winner.MarkCompleted(now.AddMinutes(2));
        await Check.ThrowsAsync<ConflictException>(() => repository.SaveAsync(22000, winner, 2, default),
            "Update rechecks owner within its CAS statement.");
        Check.That(await db.GrammarPointProgress.Where(row => row.Id == progress.Id).Select(row => row.Version).SingleAsync() == 2,
            "Forbidden and stale writers preserve the current version.");

        var raceContext = (await repository.FindContextAsync(21000, 21001, racePointId, default))!;
        var duplicateId = GrammarPointProgress.Create(progress.Id, raceContext.Profile, raceContext.Point, raceContext.Language, now);
        await Check.ThrowsAsync<ConflictException>(() => repository.SaveAsync(21000, duplicateId, 0, default),
            "A Snowflake identifier collision maps to a conflict.");
        var current = (await repository.FindContextAsync(21000, 21001, pointId, default))!.Progress!;
        await SetPublication(pointId, false);
        await Check.ThrowsAsync<ConflictException>(() => repository.SaveAsync(21000, current, current.Version, default),
            "A no-op still rechecks publication after the read.");
        await SetPublication(pointId, true);

        var inserting = GrammarPointProgress.Create(ids.NewId(), raceContext.Profile, raceContext.Point, raceContext.Language, now);
        await RejectDuringCatalogUpdate(() => repository.SaveAsync(21000, inserting, 0, default));
        Check.That(!await db.GrammarPointProgress.AnyAsync(row => row.GrammarPointId == racePointId && row.LearningProfileId == 21001),
            "A publication change while INSERT waits cannot create progress.");
        await SetPublication(racePointId, true);
        await repository.SaveAsync(21000, inserting, 0, default);
        var updating = (await repository.FindContextAsync(21000, 21001, racePointId, default))!.Progress!;
        updating.MarkCompleted(now.AddMinutes(1));
        await RejectDuringCatalogUpdate(() => repository.SaveAsync(21000, updating, 1, default));
        Check.That(await db.GrammarPointProgress.Where(row => row.Id == inserting.Id).Select(row => row.Version).SingleAsync() == 1,
            "A publication change while UPDATE waits preserves the old version.");
        await SetPublication(racePointId, true);

        // The server clock may lag an already recorded study timestamp.
        await db.GrammarPointProgress.Where(row => row.Id == inserting.Id).ExecuteUpdateAsync(setters => setters
            .SetProperty(row => row.LastStudiedAt, now.AddHours(1)).SetProperty(row => row.UpdatedAt, now.AddHours(1)));

        async Task SetPublication(long id, bool published) => await db.GrammarPoints.Where(point => point.Id == id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(point => point.IsPublished, published)
                .SetProperty(point => point.Version, point => point.Version + 1).SetProperty(point => point.UpdatedAt, now));

        async Task RejectDuringCatalogUpdate(Func<Task> write)
        {
            await using var blocker = new NpgsqlConnection(database);
            await blocker.OpenAsync();
            await using var transaction = await blocker.BeginTransactionAsync();
            await using (var command = new NpgsqlCommand("""
                UPDATE grammar_points SET is_published = FALSE, version = version + 1, updated_at = @now WHERE id = @id
                """, blocker, transaction))
            {
                command.Parameters.AddWithValue("id", racePointId);
                command.Parameters.AddWithValue("now", now);
                await command.ExecuteNonQueryAsync();
            }
            var pending = write();
            var observedWait = await WaitForCatalogLock(database, pending);
            await transaction.CommitAsync();
            await Check.ThrowsAsync<ConflictException>(() => pending, "Waiting writer rechecks publication after the lock is released.");
            Check.That(observedWait, "The writer held its request until the catalog transaction finished.");
        }
    }

    private static async Task<bool> WaitForCatalogLock(string database, Task pending)
    {
        await using var observer = new NpgsqlConnection(database);
        await observer.OpenAsync();
        var elapsed = Stopwatch.StartNew();
        while (!pending.IsCompleted && elapsed.Elapsed < TimeSpan.FromSeconds(5))
        {
            await using var query = new NpgsqlCommand("""
                SELECT EXISTS (
                    SELECT 1 FROM pg_stat_activity
                    WHERE datname = current_database() AND wait_event_type = 'Lock'
                        AND query LIKE '%grammar_point_progress%'
                )
                """, observer);
            if ((bool)(await query.ExecuteScalarAsync())!) return true;
            await Task.Delay(20);
        }
        return false;
    }
}
