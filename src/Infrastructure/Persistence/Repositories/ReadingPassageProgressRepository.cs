using System.Linq.Expressions;
using Domain.ReadingPractice;
using Infrastructure.Persistence.Queries;
using Domain.Languages;
using Domain.LearningProgress;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Models;
using Application.LearningProgress.Models;
using Domain.Reading;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

internal sealed class ReadingPassageProgressRepository(ApplicationDbContext db) : IReadingPassageProgressRepository
{
    // Include previously started hidden passages, so disabling a catalog never erases a learner's results.
    private IQueryable<ReadingPassage> OwnedPassages(long userId, long profileId) =>
        from profile in db.LearningProfiles.AsNoTracking()
        join language in db.Languages.AsNoTracking() on profile.TargetLanguage equals language.Code
        join passage in db.ReadingPassages.AsNoTracking() on language.Id equals passage.LanguageId
        where profile.Id == profileId && profile.UserId == userId && (passage.IsPublished ||
            db.ReadingPassageProgress.Any(progress => progress.LearningProfileId == profileId && progress.TargetLanguage == profile.TargetLanguage && progress.ReadingPassageId == passage.Id))
        select passage;

    private sealed class ProgressRow
    {
        public required ReadingPassage Passage { get; init; }
        public required Language Language { get; init; }
        public ReadingPassageProgress? Progress { get; init; }
        public int AvailableQuestionCount { get; init; }
    }

    private IQueryable<ProgressRow> Rows(long userId, long profileId)
    {
        var eligible = ReadingSources.CurrentQuestionsForProfile(db, userId, profileId);
        return from passage in OwnedPassages(userId, profileId)
        join language in db.Languages.AsNoTracking() on passage.LanguageId equals language.Id
        from progress in db.ReadingPassageProgress.AsNoTracking()
            .Where(progress => progress.LearningProfileId == profileId && progress.TargetLanguage == language.Code && progress.ReadingPassageId == passage.Id).DefaultIfEmpty()
        select new ProgressRow { Passage = passage, Language = language, Progress = progress,
            AvailableQuestionCount = eligible.Count(source => source.Question.ReadingPassageId == passage.Id) };
    }

    private static Expression<Func<ProgressRow, ReadingPassageProgressDto>> Project(long profileId) => row =>
        new ReadingPassageProgressDto(profileId.ToString(), row.Passage.Id.ToString(), row.Passage.Code, row.Passage.SortOrder,
            row.Passage.IsPublished && row.Language.IsEnabled && row.AvailableQuestionCount >= ReadingPracticeSession.MinQuestions,
            row.AvailableQuestionCount,
            row.Progress == null ? 0 : row.Progress.CompletedSessionCount, row.Progress == null ? 0 : row.Progress.AnsweredQuestionCount,
            row.Progress == null ? 0 : row.Progress.CorrectAnswerCount, row.Progress == null ? null : row.Progress.LastPracticedAt,
            row.Progress == null ? 0 : row.Progress.Version, row.Progress == null ? null : (DateTimeOffset?)row.Progress.CreatedAt,
            row.Progress == null ? null : (DateTimeOffset?)row.Progress.UpdatedAt);

    public async Task<ReadingPassageProgressSummaryDto> GetSummaryAsync(long userId, long profileId, CancellationToken ct)
    {
        var row = await (
            from profile in db.LearningProfiles.AsNoTracking()
            where profile.Id == profileId && profile.UserId == userId
            from passage in db.ReadingPassages.AsNoTracking().Where(passage =>
                db.Languages.Any(language => language.Id == passage.LanguageId && language.Code == profile.TargetLanguage) &&
                (passage.IsPublished || db.ReadingPassageProgress.Any(progress => progress.LearningProfileId == profileId && progress.TargetLanguage == profile.TargetLanguage && progress.ReadingPassageId == passage.Id))).DefaultIfEmpty()
            from progress in db.ReadingPassageProgress.AsNoTracking()
                .Where(progress => progress.LearningProfileId == profileId && progress.TargetLanguage == profile.TargetLanguage && progress.ReadingPassageId == (long?)passage.Id).DefaultIfEmpty()
            group new { passage, progress } by new { profile.Id, profile.TargetLanguage } into grouped
            select new ReadingPassageProgressSummaryDto(grouped.Key.Id.ToString(), grouped.Key.TargetLanguage,
                grouped.Count(row => row.passage != null), grouped.Count(row => row.progress != null && row.progress.CompletedSessionCount > 0),
                grouped.Sum(row => row.progress == null ? 0 : row.progress.CompletedSessionCount),
                grouped.Sum(row => row.progress == null ? 0 : row.progress.AnsweredQuestionCount),
                grouped.Sum(row => row.progress == null ? 0 : row.progress.CorrectAnswerCount),
                grouped.Max(row => row.progress == null ? null : row.progress.LastPracticedAt))).SingleOrDefaultAsync(ct);
        return row ?? throw new NotFoundException("Learning profile was not found.");
    }

    public async Task<ReadingPassageProgressPage> GetPageAsync(long userId, long profileId, int pageSize, CatalogCursor? cursor, CancellationToken ct)
    {
        var query = Rows(userId, profileId);
        if (cursor is not null) query = query.Where(row => row.Passage.SortOrder > cursor.SortOrder ||
            (row.Passage.SortOrder == cursor.SortOrder && row.Passage.Id > cursor.Id));
        var items = await query.OrderBy(row => row.Passage.SortOrder).ThenBy(row => row.Passage.Id).Take(pageSize + 1)
            .Select(Project(profileId)).ToListAsync(ct);
        if (items.Count == 0 && !await db.LearningProfiles.AnyAsync(profile => profile.Id == profileId && profile.UserId == userId, ct))
            throw new NotFoundException("Learning profile was not found.");
        var hasNext = items.Count > pageSize;
        if (hasNext) items.RemoveAt(items.Count - 1);
        return new(items, hasNext ? CatalogCursor.Encode(items[^1].SortOrder, items[^1].ReadingPassageId) : null);
    }

    public Task<ReadingPassageProgressDto?> GetPassageAsync(long userId, long profileId, long passageId, CancellationToken ct) =>
        Rows(userId, profileId).Where(row => row.Passage.Id == passageId).Select(Project(profileId)).SingleOrDefaultAsync(ct);
}
