using Domain.ReadingPractice;

namespace Application.ReadingPractice.Queries.GetReadingPracticeSessions;

public sealed record GetReadingPracticeSessionsQuery(long ProfileId, string? PassageCode = null,
    ReadingPracticeSessionStatus? Status = null, int PageSize = 20, string? Before = null);
