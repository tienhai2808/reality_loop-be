namespace Application.ReadingPractice.Models;

public sealed record ReadingPracticePassageOptionDto(string Id, string Code, string NativeTitle, string Title,
    string? TranslationLocale, bool IsTranslationFallback, int AvailableQuestionCount, int SortOrder, long Version)
{
    public bool CanStart => AvailableQuestionCount >= Domain.ReadingPractice.ReadingPracticeSession.MinQuestions;
}
