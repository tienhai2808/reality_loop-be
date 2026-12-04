namespace Application.LearningTopics.Models;

public sealed record LearningTopicDto(LearningTopicSummaryDto Topic, string? Introduction,
    IReadOnlyList<LearningTopicRuleDto> Rules);
