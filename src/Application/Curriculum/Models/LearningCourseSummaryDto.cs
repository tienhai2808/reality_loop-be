namespace Application.Curriculum.Models;

public sealed record LearningCourseSummaryDto(string Id, string LanguageCode, string Code, string NativeTitle, string Title, string? TranslationLocale,
    bool IsTranslationFallback, long? TranslationVersion, int SortOrder, long Version, DateTimeOffset UpdatedAt, int UnitCount);
