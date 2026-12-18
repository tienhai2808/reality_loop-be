using Application.LearningTopicPractice.Models;
using Domain.LearningProgress;
using Domain.LearningTopicPractice;

namespace Application.Common.Interfaces;

public interface ILearningTopicPracticeRepository
{
    Task<LearningTopicPracticeOptionsDto?> GetOptionsAsync(long userId, long profileId, CancellationToken ct);
    Task<LearningTopicPracticeContext?> GetContextAsync(long userId, long profileId, string topicCode, CancellationToken ct);
    Task<IReadOnlyList<LearningTopicPracticeCandidate>> SampleAsync(long topicId, int count, CancellationToken ct);
    Task<LearningTopicPracticeSession?> FindRequestAsync(long userId, long profileId, Guid requestId, string topicCode, int count, CancellationToken ct);
    Task<LearningTopicPracticeSession> CreateAsync(long userId, string topicCode, LearningTopicPracticeSession session, LearningTopicProgress progress, CancellationToken ct);
    Task<LearningTopicPracticeSession?> FindOwnedAsync(long userId, long profileId, long sessionId, CancellationToken ct);
    Task<LearningTopicPracticeSessionPage> GetPageAsync(long userId, long profileId, string? topicCode,
        LearningTopicPracticeSessionStatus? status, int pageSize, long? before, CancellationToken ct);
    Task SaveAnswerAsync(long userId, LearningTopicPracticeSession session, LearningTopicPracticeSessionItem item, long expectedVersion, CancellationToken ct);
    Task SaveAbandonAsync(long userId, LearningTopicPracticeSession session, long expectedVersion, CancellationToken ct);
}
