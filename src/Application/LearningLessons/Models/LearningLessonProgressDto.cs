namespace Application.LearningLessons.Models;

public sealed record LearningLessonProgressDto(string LearningProfileId, string LearningLessonId, string CourseId,
    string CourseCode, string UnitId, string UnitCode, string LessonCode, string Title, string? TranslationLocale,
    long LessonVersion, long CompletedSessionCount, bool IsCurrentCompleted, string? ActiveSessionId,
    DateTimeOffset? FirstCompletedAt, DateTimeOffset? LastCompletedAt, long? LastCompletedLessonVersion,
    string? LastCompletedContentRevision, long? Version, DateTimeOffset? UpdatedAt);

public sealed record LearningLessonProgressPage(IReadOnlyList<LearningLessonProgressDto> Items, string? NextCursor);

public sealed record LearningLessonProgressSummaryDto(string LearningProfileId, string TargetLanguage,
    int TotalLessons, int CompletedLessons, int PreviouslyCompletedLessons, int ActiveLessons)
{
    public int RemainingLessons => TotalLessons - CompletedLessons;
    public decimal CompletionPercentage => TotalLessons == 0 ? 0 : Math.Round(100m * CompletedLessons / TotalLessons, 2);
}

public sealed record LearningLessonNextDto(string LearningProfileId, string TargetLanguage, bool IsLanguageEnabled,
    bool HasPublishedLessons, bool AllCompleted, LearningLessonProgressDto? Lesson);
