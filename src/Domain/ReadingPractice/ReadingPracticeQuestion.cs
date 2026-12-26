using Domain.Reading;

namespace Domain.ReadingPractice;

// Validated snapshot input for the session aggregate.
public sealed class ReadingPracticeQuestion
{
    private readonly string[] _options;

    private ReadingPracticeQuestion(long id, ReadingPassage passage, ReadingQuestion question, ReadingQuestionTranslation translation)
    {
        Id = id;
        ReadingPassageId = passage.Id;
        LanguageId = passage.LanguageId;
        PassageVersion = passage.Version;
        ReadingQuestionId = question.Id;
        QuestionVersion = question.Version;
        TranslationVersion = translation.Version;
        TranslationLocale = translation.Locale;
        QuestionCode = question.Code;
        Prompt = translation.Prompt;
        _options = translation.Options;
        CorrectOptionIndex = question.CorrectOptionIndex;
        Explanation = translation.Explanation;
        SourceUpdatedAt = new[] { passage.UpdatedAt, question.UpdatedAt, translation.UpdatedAt }.Max();
    }

    public long Id { get; }
    public long ReadingPassageId { get; }
    public long LanguageId { get; }
    public long PassageVersion { get; }
    public long ReadingQuestionId { get; }
    public long QuestionVersion { get; }
    public long TranslationVersion { get; }
    public string TranslationLocale { get; }
    public string QuestionCode { get; }
    public string Prompt { get; }
    public IReadOnlyList<string> Options => Array.AsReadOnly(_options);
    public int CorrectOptionIndex { get; }
    public string Explanation { get; }
    public DateTimeOffset SourceUpdatedAt { get; }

    public static ReadingPracticeQuestion Create(long id, ReadingPassage passage, ReadingQuestion question,
        ReadingQuestionTranslation translation)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentNullException.ThrowIfNull(passage);
        ArgumentNullException.ThrowIfNull(question);
        ArgumentNullException.ThrowIfNull(translation);
        if (question.ReadingPassageId != passage.Id || translation.ReadingQuestionId != question.Id)
            throw new ArgumentException("The question and translation must belong to the same passage.");
        if (!passage.IsPublished || !question.IsPublished)
            throw new ArgumentException("Reading practice requires a published passage and question.");
        if (question.PassageVersion != passage.Version || translation.QuestionVersion != question.Version ||
            translation.Options.Length != question.Options.Length)
            throw new ArgumentException("Reading practice requires matching passage, question and translation editions.");
        return new ReadingPracticeQuestion(id, passage, question, translation);
    }
}
