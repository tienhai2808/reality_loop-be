using Application.LearningLessons.Models;

namespace Application.Common.Interfaces;

public interface ILearningLessonReadRepository
{
    Task<LearningLessonProgressPage> GetProgressAsync(long userId, long profileId, long? courseId, long? unitId,
        int pageSize, long? after, CancellationToken ct);
    Task<LearningLessonProgressDto?> GetProgressDetailAsync(long userId, long profileId, long lessonId, CancellationToken ct);
    Task<LearningLessonProgressSummaryDto?> GetSummaryAsync(long userId, long profileId, long? courseId, long? unitId, CancellationToken ct);
    Task<LearningLessonNextDto?> GetNextAsync(long userId, long profileId, long? courseId, CancellationToken ct);
}
