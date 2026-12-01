using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Models;
using Application.LearningProgress.Models;
using Domain.Grammar;
using Domain.LearningProgress;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Infrastructure.Persistence.Repositories;

internal sealed class GrammarPointProgressRepository(ApplicationDbContext db) : IGrammarPointProgressRepository
{
    private IQueryable<GrammarPoint> OwnedPoints(long userId, long profileId) =>
        from profile in db.LearningProfiles.AsNoTracking()
        join language in db.Languages.AsNoTracking() on profile.TargetLanguage equals language.Code
        join point in db.GrammarPoints.AsNoTracking() on language.Id equals point.LanguageId
        where profile.Id == profileId && profile.UserId == userId && language.IsEnabled && point.IsPublished
        select point;

    public async Task<GrammarProgressSummaryDto> GetSummaryAsync(long userId, long profileId, CancellationToken ct)
    {
        // Retain the owned profile when its enabled language has no published points.
        var row = await (
            from profile in db.LearningProfiles.AsNoTracking()
            where profile.Id == profileId && profile.UserId == userId
            from language in db.Languages.AsNoTracking()
                .Where(language => language.Code == profile.TargetLanguage && language.IsEnabled).DefaultIfEmpty()
            from point in db.GrammarPoints.AsNoTracking()
                .Where(point => point.LanguageId == (long?)language.Id && point.IsPublished).DefaultIfEmpty()
            from progress in db.GrammarPointProgress.AsNoTracking()
                .Where(progress => progress.LearningProfileId == profile.Id && progress.GrammarPointId == (long?)point.Id).DefaultIfEmpty()
            group new { point, progress } by new { profile.Id, profile.TargetLanguage } into grouped
            select new
            {
                grouped.Key.Id, grouped.Key.TargetLanguage,
                Total = grouped.Count(row => row.point != null),
                Learning = grouped.Count(row => row.progress != null && row.progress.Status == GrammarPointProgressStatus.Learning),
                Completed = grouped.Count(row => row.progress != null && row.progress.Status == GrammarPointProgressStatus.Completed),
                LastStudiedAt = grouped.Max(row => (DateTimeOffset?)row.progress.LastStudiedAt)
            }).SingleOrDefaultAsync(ct);
        if (row is null) throw new NotFoundException("Learning profile was not found.");
        return new GrammarProgressSummaryDto(row.Id.ToString(), row.TargetLanguage, row.Total,
            row.Total - row.Learning - row.Completed, row.Learning, row.Completed, row.LastStudiedAt);
    }

    public async Task<GrammarPointProgressPage> GetPageAsync(long userId, long profileId, GrammarPointLearningState? status,
        int pageSize, CatalogCursor? cursor, CancellationToken ct)
    {
        var query = from point in OwnedPoints(userId, profileId)
                    from progress in db.GrammarPointProgress.AsNoTracking()
                        .Where(progress => progress.LearningProfileId == profileId && progress.GrammarPointId == point.Id).DefaultIfEmpty()
                    select new { Point = point, Progress = progress };
        if (status == GrammarPointLearningState.NotStarted) query = query.Where(row => row.Progress == null);
        else if (status is not null)
        {
            var storedStatus = status == GrammarPointLearningState.Completed
                ? GrammarPointProgressStatus.Completed : GrammarPointProgressStatus.Learning;
            query = query.Where(row => row.Progress != null && row.Progress.Status == storedStatus);
        }
        if (cursor is not null)
            query = query.Where(row => row.Point.SortOrder > cursor.SortOrder ||
                (row.Point.SortOrder == cursor.SortOrder && row.Point.Id > cursor.Id));
        var items = await query.OrderBy(row => row.Point.SortOrder).ThenBy(row => row.Point.Id).Take(pageSize + 1)
            .Select(row => new GrammarPointProgressDto(profileId.ToString(), row.Point.Id.ToString(), row.Point.Code, row.Point.SortOrder,
                row.Progress == null ? GrammarPointLearningState.NotStarted :
                    row.Progress.Status == GrammarPointProgressStatus.Completed ? GrammarPointLearningState.Completed : GrammarPointLearningState.Learning,
                row.Progress == null ? 0 : row.Progress.Version,
                row.Progress == null ? null : (DateTimeOffset?)row.Progress.LastStudiedAt,
                row.Progress == null ? null : row.Progress.CompletedAt,
                row.Progress == null ? null : (DateTimeOffset?)row.Progress.CreatedAt,
                row.Progress == null ? null : (DateTimeOffset?)row.Progress.UpdatedAt)).ToListAsync(ct);
        if (items.Count == 0 && !await db.LearningProfiles.AnyAsync(profile => profile.Id == profileId && profile.UserId == userId, ct))
            throw new NotFoundException("Learning profile was not found.");
        var hasNext = items.Count > pageSize;
        if (hasNext) items.RemoveAt(items.Count - 1);
        return new GrammarPointProgressPage(items, hasNext
            ? CatalogCursor.Encode(items[^1].SortOrder, items[^1].GrammarPointId) : null);
    }

    public Task<GrammarPointProgressDto?> GetPointAsync(long userId, long profileId, long pointId, CancellationToken ct) =>
        (from point in OwnedPoints(userId, profileId).Where(point => point.Id == pointId)
         from progress in db.GrammarPointProgress.AsNoTracking()
             .Where(progress => progress.LearningProfileId == profileId && progress.GrammarPointId == point.Id).DefaultIfEmpty()
         select new GrammarPointProgressDto(profileId.ToString(), point.Id.ToString(), point.Code, point.SortOrder,
             progress == null ? GrammarPointLearningState.NotStarted :
                 progress.Status == GrammarPointProgressStatus.Completed ? GrammarPointLearningState.Completed : GrammarPointLearningState.Learning,
             progress == null ? 0 : progress.Version,
             progress == null ? null : (DateTimeOffset?)progress.LastStudiedAt,
             progress == null ? null : progress.CompletedAt,
             progress == null ? null : (DateTimeOffset?)progress.CreatedAt,
             progress == null ? null : (DateTimeOffset?)progress.UpdatedAt)).SingleOrDefaultAsync(ct);

    public Task<GrammarPointProgressContext?> FindContextAsync(long userId, long profileId, long pointId, CancellationToken ct) =>
        (from profile in db.LearningProfiles.AsNoTracking()
         join language in db.Languages.AsNoTracking() on profile.TargetLanguage equals language.Code
         join point in db.GrammarPoints.AsNoTracking() on language.Id equals point.LanguageId
         from progress in db.GrammarPointProgress.AsNoTracking()
             .Where(progress => progress.LearningProfileId == profile.Id && progress.GrammarPointId == point.Id).DefaultIfEmpty()
         where profile.Id == profileId && profile.UserId == userId && language.IsEnabled && point.IsPublished && point.Id == pointId
         select new GrammarPointProgressContext(profile, language, point, progress)).SingleOrDefaultAsync(ct);

    public async Task SaveAsync(long userId, GrammarPointProgress progress, long expectedVersion, CancellationToken ct)
    {
        try
        {
            if (expectedVersion == 0)
            {
                // Source row locks last for this atomic statement and recheck concurrent catalog changes.
                var inserted = await db.Database.ExecuteSqlInterpolatedAsync($"""
                    INSERT INTO grammar_point_progress
                        (id, learning_profile_id, grammar_point_id, status, last_studied_at,
                            completed_at, version, created_at, updated_at)
                    SELECT {progress.Id}, profile.id, point.id, {progress.Status.ToString()}, {progress.LastStudiedAt},
                        CAST({progress.CompletedAt} AS timestamptz), {progress.Version}, {progress.CreatedAt}, {progress.UpdatedAt}
                    FROM learning_profiles AS profile
                    JOIN languages AS language ON language.code = profile.target_language AND language.is_enabled
                    JOIN grammar_points AS point ON point.language_id = language.id AND point.is_published
                    WHERE profile.id = {progress.LearningProfileId} AND profile.user_id = {userId} AND point.id = {progress.GrammarPointId}
                    FOR SHARE OF profile, language, point
                    ON CONFLICT (learning_profile_id, grammar_point_id) DO NOTHING
                    """, ct);
                if (inserted == 1) return;
            }
            else if (progress.Version == expectedVersion)
            {
                var eligiblePoints = OwnedPoints(userId, progress.LearningProfileId);
                if (await db.GrammarPointProgress.AnyAsync(row => row.Id == progress.Id &&
                    row.LearningProfileId == progress.LearningProfileId && row.GrammarPointId == progress.GrammarPointId &&
                    row.Version == expectedVersion && eligiblePoints.Any(point => point.Id == row.GrammarPointId), ct)) return;
            }
            else
            {
                // Root CAS and catalog eligibility are evaluated in one atomic UPDATE.
                var updated = await db.Database.ExecuteSqlInterpolatedAsync($"""
                    WITH eligible AS MATERIALIZED (
                        SELECT profile.id AS profile_id, point.id AS point_id
                        FROM learning_profiles AS profile
                        JOIN languages AS language ON language.code = profile.target_language AND language.is_enabled
                        JOIN grammar_points AS point ON point.language_id = language.id AND point.is_published
                        WHERE profile.id = {progress.LearningProfileId} AND profile.user_id = {userId} AND point.id = {progress.GrammarPointId}
                        FOR SHARE OF profile, language, point
                    )
                    UPDATE grammar_point_progress AS progress
                    SET status = {progress.Status.ToString()}, last_studied_at = {progress.LastStudiedAt},
                        completed_at = CAST({progress.CompletedAt} AS timestamptz), version = {progress.Version}, updated_at = {progress.UpdatedAt}
                    FROM eligible
                    WHERE progress.id = {progress.Id} AND progress.learning_profile_id = eligible.profile_id
                        AND progress.grammar_point_id = eligible.point_id AND progress.version = {expectedVersion}
                    """, ct);
                if (updated == 1) return;
            }
            throw new ConflictException("The grammar progress or catalog changed. Reload this point before retrying.");
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new ConflictException("The grammar progress identifier already exists. Reload this point before retrying.");
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            throw new NotFoundException("Learning profile or grammar point is no longer available.");
        }
    }
}
