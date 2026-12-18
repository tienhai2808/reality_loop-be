namespace Application.ListeningPractice.Models;

public sealed record ListeningPracticeTopicOptionDto(string Id, string Code, string Name,
    string? TranslationLocale, bool IsTranslationFallback, int AvailableQuestionCount, int SortOrder)
{
    public bool CanStart => AvailableQuestionCount >= Domain.ListeningPractice.ListeningPracticeSession.MinQuestions;
}
