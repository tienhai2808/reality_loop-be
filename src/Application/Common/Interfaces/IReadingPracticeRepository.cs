using Application.Common.Models;
using Application.ReadingPractice.Models;
using Domain.LearningProgress;
using Domain.ReadingPractice;

namespace Application.Common.Interfaces;

public interface IReadingPracticeRepository
{
    Task<ReadingPracticeOptionsDto?> GetOptionsAsync(long userId, long profileId, int pageSize, CatalogCursor? cursor, CancellationToken ct);
    Task<ReadingPracticeContext?> GetContextAsync(long userId, long profileId, string passageCode, CancellationToken ct);
    Task<IReadOnlyList<ReadingPracticeCandidate>> SampleAsync(long passageId, string locale, int count, CancellationToken ct);
    Task<ReadingPracticeSession?> FindRequestAsync(long userId, long profileId, Guid requestId, string passageCode, long passageVersion, int count, CancellationToken ct);
    Task<ReadingPracticeSession> CreateAsync(long userId, string passageCode, ReadingPracticeSession session, ReadingPassageProgress progress, CancellationToken ct);
    Task<ReadingPracticeSession?> FindOwnedAsync(long userId, long profileId, long sessionId, CancellationToken ct);
    Task<ReadingPracticeSessionPage> GetPageAsync(long userId, long profileId, string? passageCode,
        ReadingPracticeSessionStatus? status, int pageSize, long? before, CancellationToken ct);
    Task SaveAnswerAsync(long userId, ReadingPracticeSession session, ReadingPracticeSessionItem item, long expectedVersion, CancellationToken ct);
    Task SaveAbandonAsync(long userId, ReadingPracticeSession session, long expectedVersion, CancellationToken ct);
}
