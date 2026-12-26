using Domain.Common;

namespace Domain.Curriculum;

public sealed class LearningLessonTranslation : Entity
{
    private LearningLessonTranslation() { }

    public long LearningLessonId { get; private init; }
    public long LessonVersion { get; private set; }
    public string Locale { get; private init; } = null!;
    public string Title { get; private set; } = null!;
    public string Objective { get; private set; } = null!;
    public long Version { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static LearningLessonTranslation Create(long id, LearningLesson source, string locale,
        string title, string objective, DateTimeOffset now)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentNullException.ThrowIfNull(source);
        if (now < source.UpdatedAt) throw new ArgumentException("Translation cannot precede its source update.", nameof(now));
        var tag = LanguageTag.Normalize(locale, nameof(locale));
        var heading = FoundationContentValidation.RequiredText(title, LearningLesson.NativeTitleMaxLength, nameof(title));
        var text = FoundationContentValidation.RequiredText(objective, LearningLesson.NativeObjectiveMaxLength, nameof(objective));
        var timestamp = now.ToUniversalTime();
        return new LearningLessonTranslation
        {
            Id = id,
            LearningLessonId = source.Id,
            LessonVersion = source.Version,
            Locale = tag,
            Title = heading,
            Objective = text,
            Version = 1,
            CreatedAt = timestamp,
            UpdatedAt = timestamp
        };
    }

    public void Update(LearningLesson source, string title, string objective, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source.Id != LearningLessonId) throw new ArgumentException("Translation must retain the same source.", nameof(source));
        if (now < source.UpdatedAt) throw new ArgumentException("Translation cannot precede its source update.", nameof(now));
        var heading = FoundationContentValidation.RequiredText(title, LearningLesson.NativeTitleMaxLength, nameof(title));
        var text = FoundationContentValidation.RequiredText(objective, LearningLesson.NativeObjectiveMaxLength, nameof(objective));
        var change = FoundationContentValidation.Next(Version, UpdatedAt, now);
        LessonVersion = source.Version;
        Title = heading;
        Objective = text;
        Version = change.Version;
        UpdatedAt = change.UpdatedAt;
    }
}
