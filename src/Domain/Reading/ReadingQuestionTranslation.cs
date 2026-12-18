using Domain.Common;

namespace Domain.Reading;

public sealed class ReadingQuestionTranslation : Entity
{
    public const int ExplanationMaxLength = 4000;
    private string[] _options = [];

    private ReadingQuestionTranslation() { }

    public long ReadingQuestionId { get; private init; }
    public long QuestionVersion { get; private set; }
    public string Locale { get; private init; } = null!;
    public string Prompt { get; private set; } = null!;
    public string[] Options => (string[])_options.Clone();
    public string Explanation { get; private set; } = null!;
    public long Version { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static ReadingQuestionTranslation Create(long id, ReadingQuestion question, string locale, string prompt,
        IReadOnlyList<string> options, string explanation, DateTimeOffset now)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentNullException.ThrowIfNull(question);
        if (now < question.UpdatedAt) throw new ArgumentException("Translation time cannot precede its question.", nameof(now));
        var tag = LanguageTag.Normalize(locale, nameof(locale));
        var text = FoundationContentValidation.RequiredText(prompt, ReadingQuestion.PromptMaxLength, nameof(prompt));
        var choices = ReadingChoiceValidation.Options(options);
        if (choices.Length != question.Options.Length) throw new ArgumentException("Translated options must preserve the source option count and index order.", nameof(options));
        var feedback = FoundationContentValidation.RequiredText(explanation, ExplanationMaxLength, nameof(explanation));
        var timestamp = now.ToUniversalTime();
        return new ReadingQuestionTranslation
        {
            Id = id, ReadingQuestionId = question.Id, QuestionVersion = question.Version, Locale = tag,
            Prompt = text, _options = choices, Explanation = feedback, Version = 1, CreatedAt = timestamp, UpdatedAt = timestamp
        };
    }

    public void Update(ReadingQuestion question, string prompt, IReadOnlyList<string> options, string explanation, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(question);
        if (question.Id != ReadingQuestionId) throw new ArgumentException("Translation must remain attached to the same question.", nameof(question));
        if (now < question.UpdatedAt) throw new ArgumentException("Translation time cannot precede its question.", nameof(now));
        var text = FoundationContentValidation.RequiredText(prompt, ReadingQuestion.PromptMaxLength, nameof(prompt));
        var choices = ReadingChoiceValidation.Options(options);
        if (choices.Length != question.Options.Length) throw new ArgumentException("Translated options must preserve the source option count and index order.", nameof(options));
        var feedback = FoundationContentValidation.RequiredText(explanation, ExplanationMaxLength, nameof(explanation));
        var change = FoundationContentValidation.Next(Version, UpdatedAt, now);
        QuestionVersion = question.Version;
        Prompt = text;
        _options = choices;
        Explanation = feedback;
        Version = change.Version;
        UpdatedAt = change.UpdatedAt;
    }
}
