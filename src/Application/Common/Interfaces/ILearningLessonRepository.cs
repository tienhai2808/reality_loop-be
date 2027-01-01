using Application.LearningLessons.Models;
using Domain.LearningLessons;
using Domain.LearningProgress;

namespace Application.Common.Interfaces;

public interface ILearningLessonRepository
{
    Task<LearningLessonSession?> FindRequestAsync(long userId, long profileId, Guid requestId, CancellationToken ct);
    Task<LearningLessonPlan?> GetPlanAsync(long userId, long profileId, long lessonId, string? locale, CancellationToken ct);
    Task<LearningLessonSession> CreateAsync(long userId, LearningLessonSession session, LearningLessonProgress progress, CancellationToken ct);
    Task<LearningLessonSession?> FindOwnedAsync(long userId, long profileId, long sessionId, CancellationToken ct);
    Task<LearningLessonSessionPage> GetPageAsync(long userId, long profileId, long? lessonId, LearningLessonSessionStatus? status,
        int pageSize, long? before, CancellationToken ct);
    Task<LearningLessonPracticeEvidence?> GetEvidenceAsync(long userId, LearningLessonSessionItem item, long resultId, long? characterId, CancellationToken ct);
    Task<LearningLessonPlan?> SaveCompletionAsync(long userId, LearningLessonSession session, LearningLessonSessionItem item, long expectedVersion, CancellationToken ct);
    Task SaveAbandonAsync(long userId, LearningLessonSession session, long expectedVersion, CancellationToken ct);
}
