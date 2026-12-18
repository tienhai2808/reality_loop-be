using System.Linq.Expressions;
using Domain.ListeningPractice;
using Infrastructure.Persistence.Queries;
using Domain.Languages;
using Domain.LearningProgress;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Models;
using Application.LearningProgress.Models;
using Domain.LearningTopics;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

internal sealed class ListeningTopicProgressRepository(ApplicationDbContext db) : IListeningTopicProgressRepository
{
    // Include previously started hidden topics, so disabling a catalog never erases a learner's results.
    private IQueryable<LearningTopic> OwnedTopics(long userId, long profileId) =>
        from profile in db.LearningProfiles.AsNoTracking()
        join language in db.Languages.AsNoTracking() on profile.TargetLanguage equals language.Code
        join topic in db.LearningTopics.AsNoTracking() on language.Id equals topic.LanguageId
        where profile.Id == profileId && profile.UserId == userId && (topic.IsPublished ||
            db.ListeningTopicProgress.Any(progress => progress.LearningProfileId == profileId && progress.TargetLanguage == profile.TargetLanguage && progress.LearningTopicId == topic.Id))
        select topic;

    private sealed class ProgressRow
    {
        public required LearningTopic Topic { get; init; }
        public required Language Language { get; init; }
        public ListeningTopicProgress? Progress { get; init; }
        public int AvailableQuestionCount { get; init; }
    }

    private IQueryable<ProgressRow> Rows(long userId, long profileId)
    {
        var eligible = ListeningPracticeSources.Eligible(db);
        return from topic in OwnedTopics(userId, profileId)
        join language in db.Languages.AsNoTracking() on topic.LanguageId equals language.Id
        from progress in db.ListeningTopicProgress.AsNoTracking()
            .Where(progress => progress.LearningProfileId == profileId && progress.TargetLanguage == language.Code && progress.LearningTopicId == topic.Id).DefaultIfEmpty()
        select new ProgressRow { Topic = topic, Language = language, Progress = progress,
            AvailableQuestionCount = eligible.Count(source => source.Item.LearningTopicId == topic.Id) };
    }

    private static Expression<Func<ProgressRow, ListeningTopicProgressDto>> Project(long profileId) => row =>
        new ListeningTopicProgressDto(profileId.ToString(), row.Topic.Id.ToString(), row.Topic.Code, row.Topic.SortOrder,
            row.Topic.IsPublished && row.Language.IsEnabled && row.AvailableQuestionCount >= ListeningPracticeSession.MinQuestions,
            row.AvailableQuestionCount,
            row.Progress == null ? 0 : row.Progress.CompletedSessionCount, row.Progress == null ? 0 : row.Progress.AnsweredQuestionCount,
            row.Progress == null ? 0 : row.Progress.CorrectAnswerCount, row.Progress == null ? null : row.Progress.LastPracticedAt,
            row.Progress == null ? 0 : row.Progress.Version, row.Progress == null ? null : (DateTimeOffset?)row.Progress.CreatedAt,
            row.Progress == null ? null : (DateTimeOffset?)row.Progress.UpdatedAt);

    public async Task<ListeningTopicProgressSummaryDto> GetSummaryAsync(long userId, long profileId, CancellationToken ct)
    {
        var row = await (
            from profile in db.LearningProfiles.AsNoTracking()
            where profile.Id == profileId && profile.UserId == userId
            from topic in db.LearningTopics.AsNoTracking().Where(topic =>
                db.Languages.Any(language => language.Id == topic.LanguageId && language.Code == profile.TargetLanguage) &&
                (topic.IsPublished || db.ListeningTopicProgress.Any(progress => progress.LearningProfileId == profileId && progress.TargetLanguage == profile.TargetLanguage && progress.LearningTopicId == topic.Id))).DefaultIfEmpty()
            from progress in db.ListeningTopicProgress.AsNoTracking()
                .Where(progress => progress.LearningProfileId == profileId && progress.TargetLanguage == profile.TargetLanguage && progress.LearningTopicId == (long?)topic.Id).DefaultIfEmpty()
            group new { topic, progress } by new { profile.Id, profile.TargetLanguage } into grouped
            select new ListeningTopicProgressSummaryDto(grouped.Key.Id.ToString(), grouped.Key.TargetLanguage,
                grouped.Count(row => row.topic != null), grouped.Count(row => row.progress != null && row.progress.CompletedSessionCount > 0),
                grouped.Sum(row => row.progress == null ? 0 : row.progress.CompletedSessionCount),
                grouped.Sum(row => row.progress == null ? 0 : row.progress.AnsweredQuestionCount),
                grouped.Sum(row => row.progress == null ? 0 : row.progress.CorrectAnswerCount),
                grouped.Max(row => row.progress == null ? null : row.progress.LastPracticedAt))).SingleOrDefaultAsync(ct);
        return row ?? throw new NotFoundException("Learning profile was not found.");
    }

    public async Task<ListeningTopicProgressPage> GetPageAsync(long userId, long profileId, int pageSize, CatalogCursor? cursor, CancellationToken ct)
    {
        var query = Rows(userId, profileId);
        if (cursor is not null) query = query.Where(row => row.Topic.SortOrder > cursor.SortOrder ||
            (row.Topic.SortOrder == cursor.SortOrder && row.Topic.Id > cursor.Id));
        var items = await query.OrderBy(row => row.Topic.SortOrder).ThenBy(row => row.Topic.Id).Take(pageSize + 1)
            .Select(Project(profileId)).ToListAsync(ct);
        if (items.Count == 0 && !await db.LearningProfiles.AnyAsync(profile => profile.Id == profileId && profile.UserId == userId, ct))
            throw new NotFoundException("Learning profile was not found.");
        var hasNext = items.Count > pageSize;
        if (hasNext) items.RemoveAt(items.Count - 1);
        return new(items, hasNext ? CatalogCursor.Encode(items[^1].SortOrder, items[^1].LearningTopicId) : null);
    }

    public Task<ListeningTopicProgressDto?> GetTopicAsync(long userId, long profileId, long topicId, CancellationToken ct) =>
        Rows(userId, profileId).Where(row => row.Topic.Id == topicId).Select(Project(profileId)).SingleOrDefaultAsync(ct);
}
