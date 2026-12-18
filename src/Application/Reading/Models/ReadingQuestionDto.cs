namespace Application.Reading.Models;

public sealed record ReadingQuestionDto(string Id, string Code, string Prompt, IReadOnlyList<string> Options,
    string TranslationLocale, bool IsTranslationFallback, int SortOrder, long Version, long TranslationVersion);
