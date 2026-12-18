using Domain.Common;

namespace Domain.LearningTopicPractice;

public sealed class LearningTopicPracticeSessionItem : Entity
{
    private string[] _options = [];
    private string[] _acceptedAnswers = [];

    private LearningTopicPracticeSessionItem()
    {
    }

    public long SessionId { get; private init; }
    public long LearningTopicId { get; private init; }
    public long LanguageId { get; private init; }
    public long LearningTopicItemId { get; private init; }
    public long VocabularyEntryId { get; private init; }
    public long TopicItemVersion { get; private init; }
    public long VocabularyVersion { get; private init; }
    public int Position { get; private init; }
    public string DisplayText { get; private init; } = null!;
    public string Term { get; private init; } = null!;
    public string ExpectedAnswer { get; private init; } = null!;
    public string[] AcceptedAnswers => (string[])_acceptedAnswers.Clone();
    public string[] Options => (string[])_options.Clone();
    public int CorrectOptionIndex { get; private init; }
    public int? SelectedOptionIndex { get; private set; }
    public DateTimeOffset? AnsweredAt { get; private set; }
    public long Version { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public bool? IsCorrect => SelectedOptionIndex is { } selected ? selected == CorrectOptionIndex : null;

    internal static LearningTopicPracticeSessionItem Create(long sessionId, int position,
        LearningTopicPracticeQuestion question, DateTimeOffset now) => new()
    {
        Id = question.Id,
        SessionId = sessionId,
        LearningTopicId = question.LearningTopicId,
        LanguageId = question.LanguageId,
        LearningTopicItemId = question.LearningTopicItemId,
        VocabularyEntryId = question.VocabularyEntryId,
        TopicItemVersion = question.TopicItemVersion,
        VocabularyVersion = question.VocabularyVersion,
        Position = position,
        DisplayText = question.DisplayText,
        Term = question.Term,
        ExpectedAnswer = question.ExpectedAnswer,
        _acceptedAnswers = question.AcceptedAnswers.ToArray(),
        _options = question.Options.ToArray(),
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
