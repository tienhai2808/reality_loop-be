namespace Application.Reading.Models;

public sealed record ReadingPassageSummaryDto(string Id, string LanguageCode, string Code, string NativeTitle,
    string Title, string? TranslationLocale, bool IsTranslationFallback, int AvailableQuestionCount, int SortOrder,
    long Version, DateTimeOffset UpdatedAt)
{
    public bool CanPractice => AvailableQuestionCount > 0;
}
