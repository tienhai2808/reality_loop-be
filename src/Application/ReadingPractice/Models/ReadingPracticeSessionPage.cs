namespace Application.ReadingPractice.Models;

public sealed record ReadingPracticeSessionPage(IReadOnlyList<ReadingPracticeSessionSummaryDto> Items, string? NextCursor);
