using System.Data;
using Application.Common.Exceptions;
using Application.LearningLessons.Models;
using Domain.LearningLessons;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

internal sealed partial class LearningLessonRepository
{
    public async Task<LearningLessonPlan?> SaveCompletionAsync(long userId, LearningLessonSession session,
        LearningLessonSessionItem item, long expectedVersion, CancellationToken ct)
    {
        if (item.SessionId != session.Id) throw new InvalidOperationException("Activity must belong to the lesson session.");
        if (session.Version == expectedVersion)
        {
            await CheckCurrentAsync(userId, session, expectedVersion, ct);
            return await GetPlanAsync(userId, session.LearningProfileId, session.LearningLessonId, session.ExplanationLanguage, ct);
        }
        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, ct);
            var plan = await GetPlanAsync(userId, session.LearningProfileId, session.LearningLessonId, session.ExplanationLanguage, ct);
            if (plan?.ContentRevision != session.ContentRevision) throw ChangedContent();
            Domain.LearningProgress.LearningLessonProgress? progress = null;
            if (session.Status == LearningLessonSessionStatus.Completed)
            {
                progress = await db.LearningLessonProgress.FromSqlInterpolated($"""
                    SELECT progress.* FROM learning_lesson_progress AS progress
                    WHERE progress.learning_profile_id={session.LearningProfileId} AND progress.learning_lesson_id={session.LearningLessonId}
                        AND progress.target_language={session.TargetLanguage}
                        AND EXISTS (SELECT 1 FROM learning_profiles AS profile WHERE profile.id=progress.learning_profile_id AND profile.user_id={userId})
                    FOR UPDATE OF progress
                    """).AsNoTracking().SingleOrDefaultAsync(ct) ?? throw Changed();
                try { progress.RecordCompletedSession(session, progress.UpdatedAt > session.UpdatedAt ? progress.UpdatedAt : session.UpdatedAt); }
                catch (OverflowException) { throw new ConflictException("The lesson progress count or version cannot be incremented."); }
            }
            var updated = await Owned(userId, session.LearningProfileId).Where(row => row.Id == session.Id && row.Version == expectedVersion && row.Status == LearningLessonSessionStatus.InProgress)
                .ExecuteUpdateAsync(set => set.SetProperty(row => row.Status, session.Status).SetProperty(row => row.EndedAt, session.EndedAt)
                    .SetProperty(row => row.ProgressRecordedAt, session.ProgressRecordedAt).SetProperty(row => row.Version, session.Version)
                    .SetProperty(row => row.UpdatedAt, session.UpdatedAt), ct);
            if (updated != 1) throw Changed();
            var savedItem = await db.LearningLessonSessionItems.Where(row => row.Id == item.Id && row.SessionId == session.Id && row.Version == 1 && row.CompletedAt == null)
                .ExecuteUpdateAsync(set => set.SetProperty(row => row.CompletedAt, item.CompletedAt).SetProperty(row => row.EvidenceVersion, item.EvidenceVersion)
                    .SetProperty(row => row.EvidenceCompletedAt, item.EvidenceCompletedAt).SetProperty(row => row.WritingPracticeSessionId, item.WritingPracticeSessionId)
                    .SetProperty(row => row.HandwritingAttemptId, item.HandwritingAttemptId).SetProperty(row => row.HandwritingCharacterId, item.HandwritingCharacterId)
                    .SetProperty(row => row.GrammarPracticeSessionId, item.GrammarPracticeSessionId).SetProperty(row => row.TopicPracticeSessionId, item.TopicPracticeSessionId)
                    .SetProperty(row => row.ListeningPracticeSessionId, item.ListeningPracticeSessionId).SetProperty(row => row.ReadingPracticeSessionId, item.ReadingPracticeSessionId)
                    .SetProperty(row => row.Version, item.Version).SetProperty(row => row.UpdatedAt, item.UpdatedAt), ct);
            if (savedItem != 1) throw Changed();
            if (progress is not null)
            {
                var savedProgress = await db.LearningLessonProgress.Where(row => row.Id == progress.Id && row.Version == progress.Version - 1)
                    .ExecuteUpdateAsync(set => set.SetProperty(row => row.CompletedSessionCount, progress.CompletedSessionCount)
                        .SetProperty(row => row.FirstCompletedAt, progress.FirstCompletedAt).SetProperty(row => row.LastCompletedAt, progress.LastCompletedAt)
                        .SetProperty(row => row.LastCompletedLessonVersion, progress.LastCompletedLessonVersion)
                        .SetProperty(row => row.LastCompletedContentRevision, progress.LastCompletedContentRevision)
                        .SetProperty(row => row.Version, progress.Version).SetProperty(row => row.UpdatedAt, progress.UpdatedAt), ct);
                if (savedProgress != 1) throw Changed();
            }
            await transaction.CommitAsync(ct);
            return plan;
        }
        catch (Exception error) when (Race(error))
        { throw new ConflictException("The lesson changed or this result was already credited. Reload before retrying."); }
    }

    public async Task SaveAbandonAsync(long userId, LearningLessonSession session, long expectedVersion, CancellationToken ct)
    {
        if (session.Version == expectedVersion) { await CheckCurrentAsync(userId, session, expectedVersion, ct); return; }
        var count = await Owned(userId, session.LearningProfileId).Where(row => row.Id == session.Id && row.Version == expectedVersion && row.Status == LearningLessonSessionStatus.InProgress)
            .ExecuteUpdateAsync(set => set.SetProperty(row => row.Status, session.Status).SetProperty(row => row.EndedAt, session.EndedAt)
                .SetProperty(row => row.Version, session.Version).SetProperty(row => row.UpdatedAt, session.UpdatedAt), ct);
        if (count != 1) throw Changed();
    }

    private async Task CheckCurrentAsync(long userId, LearningLessonSession session, long expectedVersion, CancellationToken ct)
    {
        if (!await Owned(userId, session.LearningProfileId).AnyAsync(row => row.Id == session.Id && row.Version == expectedVersion && row.Status == session.Status, ct)) throw Changed();
    }
}
