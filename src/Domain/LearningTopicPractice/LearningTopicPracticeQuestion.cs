using Domain.Common;
using Domain.Languages;
using Domain.LearningTopics;
using Domain.Vocabulary;

namespace Domain.LearningTopicPractice;

// Immutable, validated input for a persisted practice aggregate.
public sealed class LearningTopicPracticeQuestion
{
    public const int MinOptions = 2;
    public const int MaxOptions = 4;

    private readonly string[] _options;
    private readonly string[] _acceptedAnswers;

    private LearningTopicPracticeQuestion(long id, LearningTopic topic, LearningTopicItem item, VocabularyEntry entry,
        Language language, string[] options, int correctOptionIndex)
    {
        Id = id;
        LearningTopicId = topic.Id;
        LanguageId = language.Id;
        TopicVersion = topic.Version;
        LearningTopicItemId = item.Id;
        VocabularyEntryId = entry.Id;
        TopicItemVersion = item.Version;
        VocabularyVersion = entry.Version;
        DisplayText = item.DisplayText;
        Term = entry.Term;
        ExpectedAnswer = entry.Reading ?? entry.Term;
        _acceptedAnswers = item.AcceptedAnswers;
        _options = options;
        CorrectOptionIndex = correctOptionIndex;
        SourceUpdatedAt = new[] { topic.UpdatedAt, item.UpdatedAt, entry.UpdatedAt, language.UpdatedAt }.Max();
    }

    public long Id { get; }
    public long LearningTopicId { get; }
    public long LanguageId { get; }
    public long TopicVersion { get; }
    public long LearningTopicItemId { get; }
    public long VocabularyEntryId { get; }
    public long TopicItemVersion { get; }
    public long VocabularyVersion { get; }
    public string DisplayText { get; }
    public string Term { get; }
    public string ExpectedAnswer { get; }
    public IReadOnlyList<string> AcceptedAnswers => Array.AsReadOnly(_acceptedAnswers);
    public IReadOnlyList<string> Options => Array.AsReadOnly(_options);
    public int CorrectOptionIndex { get; }
    public DateTimeOffset SourceUpdatedAt { get; }

    public static LearningTopicPracticeQuestion Create(long id, LearningTopic topic, LearningTopicItem item,
        VocabularyEntry entry, Language language, IReadOnlyList<string> options)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentNullException.ThrowIfNull(topic);
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(language);
        ArgumentNullException.ThrowIfNull(options);
        if (topic.LanguageId != language.Id || entry.LanguageId != language.Id || item.LearningTopicId != topic.Id ||
            item.VocabularyEntryId != entry.Id)
            throw new ArgumentException("The question's topic, item and vocabulary must belong to the same language and scope.");
        if (!topic.IsPublished || !entry.IsPublished || !language.IsEnabled)
            throw new ArgumentException("Practice requires published content and an enabled language.");
        if (options.Count is < MinOptions or > MaxOptions)
            throw new ArgumentException($"A question must have {MinOptions} to {MaxOptions} options.", nameof(options));
        var choices = options.Select(option => FoundationContentValidation.RequiredText(option, LearningTopicItem.AnswerMaxLength, nameof(options))).ToArray();
        if (choices.Distinct(StringComparer.OrdinalIgnoreCase).Count() != choices.Length)
            throw new ArgumentException("Options must be distinct after normalization, ignoring case.", nameof(options));
        var correct = Enumerable.Range(0, choices.Length).Where(index => item.Accepts(choices[index], entry)).ToArray();
        if (correct.Length != 1)
            throw new ArgumentException("Exactly one option must match the primary or an accepted alternative reading.", nameof(options));
        return new(id, topic, item, entry, language, choices, correct[0]);
    }
}
