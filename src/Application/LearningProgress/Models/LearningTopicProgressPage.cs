namespace Application.LearningProgress.Models;

public sealed record LearningTopicProgressPage(IReadOnlyList<LearningTopicProgressDto> Items, string? NextCursor);

