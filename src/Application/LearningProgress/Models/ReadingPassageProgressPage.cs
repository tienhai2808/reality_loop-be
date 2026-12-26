namespace Application.LearningProgress.Models;

public sealed record ReadingPassageProgressPage(IReadOnlyList<ReadingPassageProgressDto> Items, string? NextCursor);

