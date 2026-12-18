using Domain.Common;

namespace Domain.Reading;

public sealed class ReadingPassageTranslation : Entity
{
    public const int NotesMaxLength = 2000;

    private ReadingPassageTranslation() { }

    public long ReadingPassageId { get; private init; }
    public long PassageVersion { get; private set; }
    public string Locale { get; private init; } = null!;
    public string Title { get; private set; } = null!;
    public string Body { get; private set; } = null!;
    public string? Notes { get; private set; }
    public long Version { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static ReadingPassageTranslation Create(long id, ReadingPassage passage, string locale, string title,
        string body, string? notes, DateTimeOffset now)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentNullException.ThrowIfNull(passage);
        if (now < passage.UpdatedAt) throw new ArgumentException("Translation time cannot precede its source.", nameof(now));
        var tag = LanguageTag.Normalize(locale, nameof(locale));
        var heading = FoundationContentValidation.RequiredText(title, ReadingPassage.TitleMaxLength, nameof(title));
        var content = FoundationContentValidation.RequiredText(body, ReadingPassage.BodyMaxLength, nameof(body));
        var annotation = FoundationContentValidation.OptionalText(notes, NotesMaxLength, nameof(notes));
        var timestamp = now.ToUniversalTime();
        return new ReadingPassageTranslation
        {
            Id = id, ReadingPassageId = passage.Id, PassageVersion = passage.Version, Locale = tag,
            Title = heading, Body = content, Notes = annotation, Version = 1, CreatedAt = timestamp, UpdatedAt = timestamp
        };
    }

    public void Update(ReadingPassage passage, string title, string body, string? notes, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(passage);
        if (passage.Id != ReadingPassageId) throw new ArgumentException("Translation source must remain the same passage.", nameof(passage));
        if (now < passage.UpdatedAt) throw new ArgumentException("Translation time cannot precede its source.", nameof(now));
        var heading = FoundationContentValidation.RequiredText(title, ReadingPassage.TitleMaxLength, nameof(title));
        var content = FoundationContentValidation.RequiredText(body, ReadingPassage.BodyMaxLength, nameof(body));
        var annotation = FoundationContentValidation.OptionalText(notes, NotesMaxLength, nameof(notes));
        var change = FoundationContentValidation.Next(Version, UpdatedAt, now);
        PassageVersion = passage.Version;
        Title = heading;
        Body = content;
        Notes = annotation;
        Version = change.Version;
        UpdatedAt = change.UpdatedAt;
    }
}
