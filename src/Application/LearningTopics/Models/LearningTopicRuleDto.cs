namespace Application.LearningTopics.Models;

public sealed record LearningTopicRuleDto(string Id, string Code, string Name, string? Explanation,
    string? UsageNote, string? TranslationLocale, bool IsTranslationFallback, int SortOrder, long Version);
