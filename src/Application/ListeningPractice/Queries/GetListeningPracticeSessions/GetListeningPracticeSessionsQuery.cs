using Domain.ListeningPractice;

namespace Application.ListeningPractice.Queries.GetListeningPracticeSessions;

public sealed record GetListeningPracticeSessionsQuery(long ProfileId, string? TopicCode = null,
    ListeningPracticeSessionStatus? Status = null, int PageSize = 20, string? Before = null);
