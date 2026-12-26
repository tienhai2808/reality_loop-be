using Domain.Common;

namespace Domain.Curriculum;

public sealed class LearningCourseTranslation : Entity
{
    private LearningCourseTranslation() { }

    public long LearningCourseId { get; private init; }
    public long CourseVersion { get; private set; }
    public string Locale { get; private init; } = null!;
    public string Title { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public long Version { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static LearningCourseTranslation Create(long id, LearningCourse source, string locale,
        string title, string description, DateTimeOffset now)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentNullException.ThrowIfNull(source);
        if (now < source.UpdatedAt) throw new ArgumentException("Translation cannot precede its source update.", nameof(now));
        var tag = LanguageTag.Normalize(locale, nameof(locale));
        var heading = FoundationContentValidation.RequiredText(title, LearningCourse.NativeTitleMaxLength, nameof(title));
        var text = FoundationContentValidation.RequiredText(description, LearningCourse.NativeDescriptionMaxLength, nameof(description));
        var timestamp = now.ToUniversalTime();
        return new LearningCourseTranslation
        {
            Id = id,
            LearningCourseId = source.Id,
            CourseVersion = source.Version,
            Locale = tag,
            Title = heading,
            Description = text,
            Version = 1,
            CreatedAt = timestamp,
            UpdatedAt = timestamp
        };
    }

    public void Update(LearningCourse source, string title, string description, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source.Id != LearningCourseId) throw new ArgumentException("Translation must retain the same source.", nameof(source));
        if (now < source.UpdatedAt) throw new ArgumentException("Translation cannot precede its source update.", nameof(now));
        var heading = FoundationContentValidation.RequiredText(title, LearningCourse.NativeTitleMaxLength, nameof(title));
        var text = FoundationContentValidation.RequiredText(description, LearningCourse.NativeDescriptionMaxLength, nameof(description));
        var change = FoundationContentValidation.Next(Version, UpdatedAt, now);
        CourseVersion = source.Version;
        Title = heading;
        Description = text;
        Version = change.Version;
        UpdatedAt = change.UpdatedAt;
    }
}
