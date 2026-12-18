using Application.ListeningPractice.Models;
using Domain.LearningProgress;
using Domain.ListeningPractice;

namespace Application.Common.Interfaces;

public interface IListeningPracticeRepository
{
    Task<ListeningPracticeOptionsDto?> GetOptionsAsync(long userId, long profileId, CancellationToken ct);
    Task<ListeningPracticeContext?> GetContextAsync(long userId, long profileId, string topicCode, CancellationToken ct);
    Task<IReadOnlyList<ListeningPracticeCandidate>> SampleAsync(long topicId, int count, CancellationToken ct);
    Task<ListeningPracticeSession?> FindRequestAsync(long userId, long profileId, Guid requestId, string topicCode, int count, CancellationToken ct);
    Task<ListeningPracticeSession> CreateAsync(long userId, string topicCode, ListeningPracticeSession session, ListeningTopicProgress progress, CancellationToken ct);
    Task<ListeningPracticeSession?> FindOwnedAsync(long userId, long profileId, long sessionId, CancellationToken ct);
    Task<ListeningPracticeSessionPage> GetPageAsync(long userId, long profileId, string? topicCode,
        ListeningPracticeSessionStatus? status, int pageSize, long? before, CancellationToken ct);
    Task SaveAnswerAsync(long userId, ListeningPracticeSession session, ListeningPracticeSessionItem item, long expectedVersion, CancellationToken ct);
    Task SaveAbandonAsync(long userId, ListeningPracticeSession session, long expectedVersion, CancellationToken ct);
}
