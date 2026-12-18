namespace Application.LearningTopicPractice.Models;

public sealed record LearningTopicPracticeSessionPage(IReadOnlyList<LearningTopicPracticeSessionSummaryDto> Items, string? NextCursor);
