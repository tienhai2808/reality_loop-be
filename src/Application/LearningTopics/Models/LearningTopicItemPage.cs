namespace Application.LearningTopics.Models;

public sealed record LearningTopicItemPage(IReadOnlyList<LearningTopicItemDto> Items, string? NextCursor);
