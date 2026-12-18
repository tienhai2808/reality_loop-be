namespace Application.LearningProgress.Models;

public sealed record ListeningTopicProgressPage(IReadOnlyList<ListeningTopicProgressDto> Items, string? NextCursor);

