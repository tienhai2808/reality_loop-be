using Domain.Common;

namespace Domain.Reading;

public sealed class ReadingPassage : Entity
{
    public const int CodeMaxLength = 64;
    public const int TitleMaxLength = 200;
    public const int BodyMaxLength = 12000;

    private ReadingPassage() { }

    public long LanguageId { get; private init; }
    public string Code { get; private init; } = null!;
    public string Title { get; private set; } = null!;
    public string Body { get; private set; } = null!;
    public bool IsPublished { get; private set; }
    public int SortOrder { get; private set; }
    public long Version { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static ReadingPassage Create(long id, long languageId, string code, string title, string body,
        bool isPublished, int sortOrder, DateTimeOffset now)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(languageId);
        ArgumentOutOfRangeException.ThrowIfNegative(sortOrder);
        var stableCode = FoundationContentValidation.Code(code, nameof(code));
        var heading = FoundationContentValidation.RequiredText(title, TitleMaxLength, nameof(title));
        var content = FoundationContentValidation.RequiredText(body, BodyMaxLength, nameof(body));
        var timestamp = now.ToUniversalTime();
        return new ReadingPassage
        {
            Id = id, LanguageId = languageId, Code = stableCode, Title = heading, Body = content,
            IsPublished = isPublished, SortOrder = sortOrder, Version = 1, CreatedAt = timestamp, UpdatedAt = timestamp
        };
    }

    public void Update(string title, string body, bool isPublished, int sortOrder, DateTimeOffset now)
    {
        var heading = FoundationContentValidation.RequiredText(title, TitleMaxLength, nameof(title));
        var content = FoundationContentValidation.RequiredText(body, BodyMaxLength, nameof(body));
        ArgumentOutOfRangeException.ThrowIfNegative(sortOrder);
        var change = FoundationContentValidation.Next(Version, UpdatedAt, now);
        Title = heading;
        Body = content;
        IsPublished = isPublished;
        SortOrder = sortOrder;
        Version = change.Version;
        UpdatedAt = change.UpdatedAt;
    }
}
