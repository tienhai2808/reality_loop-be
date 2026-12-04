namespace Application.LearningTopics.Models;

public sealed record LearningTopicSummaryDto(string Id, string LanguageCode, string Code, string Name,
    string? TranslationLocale, bool IsTranslationFallback, int SortOrder, long Version);
