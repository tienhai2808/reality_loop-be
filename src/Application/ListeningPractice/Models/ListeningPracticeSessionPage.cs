namespace Application.ListeningPractice.Models;

public sealed record ListeningPracticeSessionPage(IReadOnlyList<ListeningPracticeSessionSummaryDto> Items, string? NextCursor);
