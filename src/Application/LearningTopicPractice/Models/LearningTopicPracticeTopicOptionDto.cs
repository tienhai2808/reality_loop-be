namespace Application.LearningTopicPractice.Models;

public sealed record LearningTopicPracticeTopicOptionDto(string Id, string Code, string Name,
    string? TranslationLocale, bool IsTranslationFallback, int AvailableQuestionCount, int SortOrder);
