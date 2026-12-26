using Domain.Common;

namespace Domain.Curriculum;

public sealed class LearningUnit : Entity
{
    public const int CodeMaxLength = 64;
    public const int NativeTitleMaxLength = 200;
    public const int NativeDescriptionMaxLength = 4000;

    private LearningUnit() { }

    public long LearningCourseId { get; private init; }
    public long LanguageId { get; private init; }
    public string Code { get; private init; } = null!;
    public string NativeTitle { get; private set; } = null!;
    public string NativeDescription { get; private set; } = null!;
    public bool IsPublished { get; private set; }
    public int SortOrder { get; private set; }
    public long Version { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static LearningUnit Create(long id, LearningCourse parent, string code, string nativeTitle,
        string nativeDescription, bool isPublished, int sortOrder, DateTimeOffset now)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentNullException.ThrowIfNull(parent);
        if (now < parent.UpdatedAt) throw new ArgumentException("Creation cannot precede the parent update.", nameof(now));
        ArgumentOutOfRangeException.ThrowIfNegative(sortOrder);
        var stableCode = FoundationContentValidation.Code(code, nameof(code));
        var title = FoundationContentValidation.RequiredText(nativeTitle, NativeTitleMaxLength, nameof(nativeTitle));
        var text = FoundationContentValidation.RequiredText(nativeDescription, NativeDescriptionMaxLength, nameof(nativeDescription));
        var timestamp = now.ToUniversalTime();
        return new LearningUnit
        {
            Id = id,
            LearningCourseId = parent.Id,
            LanguageId = parent.LanguageId,
            Code = stableCode,
            NativeTitle = title,
            NativeDescription = text,
            IsPublished = isPublished,
            SortOrder = sortOrder,
            Version = 1,
            CreatedAt = timestamp,
            UpdatedAt = timestamp
        };
    }

    public void Update(string nativeTitle, string nativeDescription, bool isPublished, int sortOrder, DateTimeOffset now)
    {
        var title = FoundationContentValidation.RequiredText(nativeTitle, NativeTitleMaxLength, nameof(nativeTitle));
        var text = FoundationContentValidation.RequiredText(nativeDescription, NativeDescriptionMaxLength, nameof(nativeDescription));
        ArgumentOutOfRangeException.ThrowIfNegative(sortOrder);
        var change = FoundationContentValidation.Next(Version, UpdatedAt, now);
        NativeTitle = title;
        NativeDescription = text;
        IsPublished = isPublished;
        SortOrder = sortOrder;
        Version = change.Version;
        UpdatedAt = change.UpdatedAt;
    }
}
