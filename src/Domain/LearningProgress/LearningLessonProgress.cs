using Domain.Common;
using Domain.Curriculum;
using Domain.Languages;
using Domain.LearningLessons;
using Domain.LearningProfiles;

namespace Domain.LearningProgress;

public sealed class LearningLessonProgress : Entity
{
    private LearningLessonProgress() { }
    public long LearningProfileId { get; private init; }
    public long LearningLessonId { get; private init; }
    public long LanguageId { get; private init; }
    public string TargetLanguage { get; private init; } = null!;
    public long CompletedSessionCount { get; private set; }
    public DateTimeOffset? FirstCompletedAt { get; private set; }
    public DateTimeOffset? LastCompletedAt { get; private set; }
    public long? LastCompletedLessonVersion { get; private set; }
    public string? LastCompletedContentRevision { get; private set; }
    public long Version { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static LearningLessonProgress Create(long id, LearningProfile profile, Language language, LearningCourse course,
        LearningUnit unit, LearningLesson lesson, DateTimeOffset now)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        LearningLessonSession.ValidateScope(profile, language, course, unit, lesson, now);
        var timestamp = now.ToUniversalTime();
        return new() { Id = id, LearningProfileId = profile.Id, LearningLessonId = lesson.Id, LanguageId = language.Id,
            TargetLanguage = profile.TargetLanguage, Version = 1, CreatedAt = timestamp, UpdatedAt = timestamp };
    }

    // The application must save the receipt and this row together in one transaction using both concurrency tokens.
    public bool RecordCompletedSession(LearningLessonSession session, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(session);
        if (session.LearningProfileId != LearningProfileId || session.LearningLessonId != LearningLessonId ||
            session.LanguageId != LanguageId || session.TargetLanguage != TargetLanguage)
            throw new ArgumentException("The lesson result must belong to the same profile and lesson.", nameof(session));
        if (now < UpdatedAt || now < session.UpdatedAt) throw new ArgumentException("Progress cannot precede the session or aggregate update.", nameof(now));
        if (session.Status != LearningLessonSessionStatus.Completed) throw new InvalidOperationException("Only completed lessons contribute progress.");
        if (session.ProgressRecordedAt is not null) return false;
        var count = checked(CompletedSessionCount + 1);
        var change = FoundationContentValidation.Next(Version, UpdatedAt, now);
        var first = FirstCompletedAt is { } earliest && earliest < session.EndedAt!.Value ? earliest : session.EndedAt!.Value;
        var isLatest = LastCompletedAt is null || session.EndedAt!.Value >= LastCompletedAt;
        session.RecordProgress(change.UpdatedAt);
        CompletedSessionCount = count; FirstCompletedAt = first;
        if (isLatest)
        {
            LastCompletedAt = session.EndedAt;
            LastCompletedLessonVersion = session.LessonVersion;
            LastCompletedContentRevision = session.ContentRevision;
        }
        Version = change.Version; UpdatedAt = change.UpdatedAt;
        return true;
    }
}
