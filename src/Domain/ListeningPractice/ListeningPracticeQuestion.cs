using Domain.Common;
using Domain.Languages;
using Domain.LearningTopics;
using Domain.Vocabulary;

namespace Domain.ListeningPractice;

// Validated input, not a persisted entity. Choices are written forms of the heard word/number.
public sealed class ListeningPracticeQuestion
{
    public const int MinOptions = 2;
    public const int MaxOptions = 4;
    private readonly string[] _options;

    private ListeningPracticeQuestion(long id, LearningTopic topic, LearningTopicItem item, VocabularyEntry entry,
        Language language, string audioUrl, string[] options, int correctOptionIndex)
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
        Reading = entry.Reading;
        AudioUrl = audioUrl;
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
    public string? Reading { get; }
    public string AudioUrl { get; }
    public IReadOnlyList<string> Options => Array.AsReadOnly(_options);
    public int CorrectOptionIndex { get; }
    public DateTimeOffset SourceUpdatedAt { get; }

    public static ListeningPracticeQuestion Create(long id, LearningTopic topic, LearningTopicItem item,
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
            throw new ArgumentException("Listening practice requires published content and an enabled language.");
        var audioUrl = FoundationContentValidation.AudioUrl(entry.AudioUrl)
            ?? throw new ArgumentException("Listening practice requires a valid audio URL.", nameof(entry));
        if (options.Count is < MinOptions or > MaxOptions)
            throw new ArgumentException($"A question must have {MinOptions} to {MaxOptions} options.", nameof(options));
        var choices = options.Select(option => FoundationContentValidation.RequiredText(option, LearningTopicItem.DisplayTextMaxLength, nameof(options))).ToArray();
        if (choices.Distinct(StringComparer.OrdinalIgnoreCase).Count() != choices.Length)
            throw new ArgumentException("Options must be distinct after normalization, ignoring case.", nameof(options));
        // Reading aliases belong to the reading exercise, not to the written choices of a listening exercise.
        var correct = Enumerable.Range(0, choices.Length)
            .Where(index => string.Equals(choices[index], item.DisplayText, StringComparison.OrdinalIgnoreCase)).ToArray();
        if (correct.Length != 1)
            throw new ArgumentException("Exactly one option must match the item's written display text.", nameof(options));
        return new(id, topic, item, entry, language, audioUrl, choices, correct[0]);
    }
}
