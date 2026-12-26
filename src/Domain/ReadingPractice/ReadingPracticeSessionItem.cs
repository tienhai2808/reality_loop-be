using Domain.Common;

namespace Domain.ReadingPractice;

public sealed class ReadingPracticeSessionItem : Entity
{
    private string[] _options = [];

    private ReadingPracticeSessionItem()
    {
    }

    public long SessionId { get; private init; }
    public long ReadingPassageId { get; private init; }
    public long ReadingQuestionId { get; private init; }
    public long QuestionVersion { get; private init; }
    public long TranslationVersion { get; private init; }
    public string TranslationLocale { get; private init; } = null!;
    public int Position { get; private init; }
    public string QuestionCode { get; private init; } = null!;
    public string Prompt { get; private init; } = null!;
    public string[] Options => (string[])_options.Clone();
    public string Explanation { get; private init; } = null!;
    public int CorrectOptionIndex { get; private init; }
    public int? SelectedOptionIndex { get; private set; }
    public DateTimeOffset? AnsweredAt { get; private set; }
    public long Version { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public bool? IsCorrect => SelectedOptionIndex is { } selected ? selected == CorrectOptionIndex : null;

    internal static ReadingPracticeSessionItem Create(long sessionId, int position,
        ReadingPracticeQuestion question, DateTimeOffset now) => new()
    {
        Id = question.Id,
        SessionId = sessionId,
        ReadingPassageId = question.ReadingPassageId,
        ReadingQuestionId = question.ReadingQuestionId,
        QuestionVersion = question.QuestionVersion,
        TranslationVersion = question.TranslationVersion,
        TranslationLocale = question.TranslationLocale,
        Position = position,
        QuestionCode = question.QuestionCode,
        Prompt = question.Prompt,
        _options = question.Options.ToArray(),
        Explanation = question.Explanation,
        CorrectOptionIndex = question.CorrectOptionIndex,
        Version = 1,
        CreatedAt = now,
        UpdatedAt = now
    };

    internal bool ValidateAnswer(int selectedOptionIndex)
    {
        if (selectedOptionIndex < 0 || selectedOptionIndex >= _options.Length)
            throw new ArgumentOutOfRangeException(nameof(selectedOptionIndex));
        if (SelectedOptionIndex is null) return true;
        if (SelectedOptionIndex == selectedOptionIndex) return false;
        throw new InvalidOperationException("An answered question cannot be changed to another option.");
    }

    internal void RecordAnswer(int selectedOptionIndex, DateTimeOffset now)
    {
        if (!ValidateAnswer(selectedOptionIndex)) return;
        var change = FoundationContentValidation.Next(Version, UpdatedAt, now);
        SelectedOptionIndex = selectedOptionIndex;
        AnsweredAt = change.UpdatedAt;
        UpdatedAt = change.UpdatedAt;
        Version = change.Version;
    }
}
