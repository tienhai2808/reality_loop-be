namespace Application.Curriculum.Models;

public sealed record LearningUnitSummaryDto(string Id, string LearningCourseId, string Code, string NativeTitle, string Title, string? TranslationLocale,
    bool IsTranslationFallback, long? TranslationVersion, int SortOrder, long Version, DateTimeOffset UpdatedAt, int LessonCount);
