using System.Text;
using Domain.Common;
using Domain.Vocabulary;

namespace Domain.LearningTopics;

public sealed class LearningTopicItem : Entity
{
    public const int DisplayTextMaxLength = 200;
    public const int AnswerMaxLength = 200;
    public const int MaxAlternativeAnswers = 4;

    private string[] _acceptedAnswers = [];
    private LearningTopicItem()
    {
    }

    public long LearningTopicId { get; private init; }
    public long VocabularyEntryId { get; private init; }
    public string DisplayText { get; private init; } = null!;
    public string[] AcceptedAnswers => (string[])_acceptedAnswers.Clone();
    public int SortOrder { get; private init; }
    public long Version { get; private init; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset UpdatedAt { get; private init; }

    public static LearningTopicItem Create(long id, LearningTopic topic, VocabularyEntry entry, string displayText,
        IReadOnlyList<string> acceptedAnswers, int sortOrder, DateTimeOffset now)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentNullException.ThrowIfNull(topic);
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(acceptedAnswers);
        if (topic.LanguageId != entry.LanguageId)
            throw new ArgumentException("Topic and vocabulary entry must belong to the same language.");
        if (acceptedAnswers.Count > MaxAlternativeAnswers)
            throw new ArgumentException("An item supports at most four alternative readings.", nameof(acceptedAnswers));
        var answers = acceptedAnswers.Select(answer => FoundationContentValidation.RequiredText(answer, AnswerMaxLength, nameof(acceptedAnswers))).ToArray();
        if (answers.Distinct(StringComparer.OrdinalIgnoreCase).Count() != answers.Length)
            throw new ArgumentException("Alternative readings must be distinct after normalization.", nameof(acceptedAnswers));
        ArgumentOutOfRangeException.ThrowIfNegative(sortOrder);
        return new LearningTopicItem
        {
            Id = id,
            LearningTopicId = topic.Id,
            VocabularyEntryId = entry.Id,
            DisplayText = FoundationContentValidation.RequiredText(displayText, DisplayTextMaxLength, nameof(displayText)),
            _acceptedAnswers = answers,
            SortOrder = sortOrder,
            Version = 1,
            CreatedAt = now.ToUniversalTime(),
            UpdatedAt = now.ToUniversalTime()
        };
    }

    public bool Accepts(string answer, VocabularyEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        if (entry.Id != VocabularyEntryId) throw new ArgumentException("The vocabulary entry must match this item.", nameof(entry));
        var text = FoundationContentValidation.RequiredText(answer, AnswerMaxLength, nameof(answer));
        var primary = (entry.Reading ?? entry.Term).Normalize(NormalizationForm.FormC);
        return string.Equals(text, primary, StringComparison.OrdinalIgnoreCase) ||
            _acceptedAnswers.Contains(text, StringComparer.OrdinalIgnoreCase);
    }
}
