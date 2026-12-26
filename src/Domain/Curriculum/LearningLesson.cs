using Domain.Common;

namespace Domain.Curriculum;

public sealed class LearningLesson : Entity
{
    public const int CodeMaxLength = 64;
    public const int NativeTitleMaxLength = 200;
    public const int NativeObjectiveMaxLength = 1000;

    private LearningLesson() { }

    public long LearningUnitId { get; private init; }
    public long LanguageId { get; private init; }
    public string Code { get; private init; } = null!;
    public string NativeTitle { get; private set; } = null!;
    public string NativeObjective { get; private set; } = null!;
    public bool IsPublished { get; private set; }
    public int SortOrder { get; private set; }
    public long Version { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static LearningLesson Create(long id, LearningUnit parent, string code, string nativeTitle,
        string nativeObjective, bool isPublished, int sortOrder, DateTimeOffset now)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentNullException.ThrowIfNull(parent);
        if (now < parent.UpdatedAt) throw new ArgumentException("Creation cannot precede the parent update.", nameof(now));
        ArgumentOutOfRangeException.ThrowIfNegative(sortOrder);
        var stableCode = FoundationContentValidation.Code(code, nameof(code));
        var title = FoundationContentValidation.RequiredText(nativeTitle, NativeTitleMaxLength, nameof(nativeTitle));
        var text = FoundationContentValidation.RequiredText(nativeObjective, NativeObjectiveMaxLength, nameof(nativeObjective));
        var timestamp = now.ToUniversalTime();
        return new LearningLesson
        {
            Id = id,
            LearningUnitId = parent.Id,
            LanguageId = parent.LanguageId,
            Code = stableCode,
            NativeTitle = title,
            NativeObjective = text,
            IsPublished = isPublished,
            SortOrder = sortOrder,
            Version = 1,
            CreatedAt = timestamp,
            UpdatedAt = timestamp
        };
    }

    public void Update(string nativeTitle, string nativeObjective, bool isPublished, int sortOrder, DateTimeOffset now)
    {
        var title = FoundationContentValidation.RequiredText(nativeTitle, NativeTitleMaxLength, nameof(nativeTitle));
        var text = FoundationContentValidation.RequiredText(nativeObjective, NativeObjectiveMaxLength, nameof(nativeObjective));
        ArgumentOutOfRangeException.ThrowIfNegative(sortOrder);
        var change = FoundationContentValidation.Next(Version, UpdatedAt, now);
        NativeTitle = title;
        NativeObjective = text;
        IsPublished = isPublished;
        SortOrder = sortOrder;
        Version = change.Version;
        UpdatedAt = change.UpdatedAt;
    }
}
