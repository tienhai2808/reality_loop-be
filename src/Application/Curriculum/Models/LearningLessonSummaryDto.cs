namespace Application.Curriculum.Models;

public sealed record LearningLessonSummaryDto(string Id, string LearningUnitId, string Code, string NativeTitle, string Title, string? TranslationLocale,
    bool IsTranslationFallback, long? TranslationVersion, int SortOrder, long Version, DateTimeOffset UpdatedAt, int ActivityCount);
