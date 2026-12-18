using Domain.Common;

namespace Domain.Reading;

public sealed class ReadingQuestion : Entity
{
    public const int CodeMaxLength = 64;
    public const int PromptMaxLength = 1000;
    public const int OptionMaxLength = 250;
    public const int MinOptions = 2;
    public const int MaxOptions = 4;
    private string[] _options = [];

    private ReadingQuestion() { }

    public long ReadingPassageId { get; private init; }
    public long PassageVersion { get; private set; }
    public string Code { get; private init; } = null!;
    public string Prompt { get; private set; } = null!;
    public string[] Options => (string[])_options.Clone();
    public int CorrectOptionIndex { get; private set; }
    public bool IsPublished { get; private set; }
    public int SortOrder { get; private set; }
    public long Version { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static ReadingQuestion Create(long id, ReadingPassage passage, string code, string prompt,
        IReadOnlyList<string> options, int correctOptionIndex, bool isPublished, int sortOrder, DateTimeOffset now)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentNullException.ThrowIfNull(passage);
        if (now < passage.UpdatedAt) throw new ArgumentException("Question time cannot precede its passage.", nameof(now));
        var stableCode = FoundationContentValidation.Code(code, nameof(code));
        var text = FoundationContentValidation.RequiredText(prompt, PromptMaxLength, nameof(prompt));
        var choices = ReadingChoiceValidation.Options(options);
        if (correctOptionIndex < 0 || correctOptionIndex >= choices.Length) throw new ArgumentOutOfRangeException(nameof(correctOptionIndex));
        ArgumentOutOfRangeException.ThrowIfNegative(sortOrder);
        var timestamp = now.ToUniversalTime();
        return new ReadingQuestion
        {
            Id = id, ReadingPassageId = passage.Id, PassageVersion = passage.Version, Code = stableCode,
            Prompt = text, _options = choices, CorrectOptionIndex = correctOptionIndex, IsPublished = isPublished,
            SortOrder = sortOrder, Version = 1, CreatedAt = timestamp, UpdatedAt = timestamp
        };
    }

    public void Update(ReadingPassage passage, string prompt, IReadOnlyList<string> options, int correctOptionIndex,
        bool isPublished, int sortOrder, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(passage);
        if (passage.Id != ReadingPassageId) throw new ArgumentException("Question must remain in the same passage.", nameof(passage));
        if (now < passage.UpdatedAt) throw new ArgumentException("Question time cannot precede its passage.", nameof(now));
        var text = FoundationContentValidation.RequiredText(prompt, PromptMaxLength, nameof(prompt));
        var choices = ReadingChoiceValidation.Options(options);
        if (correctOptionIndex < 0 || correctOptionIndex >= choices.Length) throw new ArgumentOutOfRangeException(nameof(correctOptionIndex));
        ArgumentOutOfRangeException.ThrowIfNegative(sortOrder);
        var change = FoundationContentValidation.Next(Version, UpdatedAt, now);
        PassageVersion = passage.Version;
        Prompt = text;
        _options = choices;
        CorrectOptionIndex = correctOptionIndex;
        IsPublished = isPublished;
        SortOrder = sortOrder;
        Version = change.Version;
        UpdatedAt = change.UpdatedAt;
    }
}
