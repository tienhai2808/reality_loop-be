using Domain.Common;
using Domain.Languages;
using Domain.LearningProfiles;
using Domain.LearningTopics;

namespace Domain.LearningTopicPractice;

public sealed class LearningTopicPracticeSession : Entity
{
    public const int MinQuestions = 5;
    public const int MaxQuestions = 10;
    private readonly List<LearningTopicPracticeSessionItem> _items = [];

    private LearningTopicPracticeSession()
    {
    }

    public Guid RequestId { get; private init; }
    public long LearningProfileId { get; private init; }
    public long LearningTopicId { get; private init; }
    public long LanguageId { get; private init; }
    public string TargetLanguage { get; private init; } = null!;
    public string ExplanationLanguage { get; private init; } = null!;
    public long TopicVersion { get; private init; }
    public int QuestionCount { get; private init; }
    public LearningTopicPracticeSessionStatus Status { get; private set; }
    public DateTimeOffset? EndedAt { get; private set; }
    public DateTimeOffset? ProgressRecordedAt { get; private set; }
    public long Version { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public IReadOnlyCollection<LearningTopicPracticeSessionItem> Items => _items.AsReadOnly();
    public int AnsweredCount { get { EnsureQuestionsLoaded(); return _items.Count(item => item.AnsweredAt is not null); } }
    public int CorrectCount { get { EnsureQuestionsLoaded(); return _items.Count(item => item.IsCorrect == true); } }

    public static LearningTopicPracticeSession Create(long id, Guid requestId, LearningProfile profile, LearningTopic topic,
        Language language, IReadOnlyList<LearningTopicPracticeQuestion> questions, DateTimeOffset now)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        if (requestId == Guid.Empty) throw new ArgumentException("Request ID must not be empty.", nameof(requestId));
        LearningTopicPracticeScope.Validate(profile, topic, language, now);
        ArgumentNullException.ThrowIfNull(questions);
        if (questions.Count is < MinQuestions or > MaxQuestions)
            throw new ArgumentException($"A session must have {MinQuestions} to {MaxQuestions} questions.", nameof(questions));
        if (questions.Any(question => question is null || question.LearningTopicId != topic.Id || question.LanguageId != language.Id ||
                question.TopicVersion != topic.Version) ||
            questions.Select(question => question.Id).Append(id).Distinct().Count() != questions.Count + 1 ||
            questions.Select(question => question.LearningTopicItemId).Distinct().Count() != questions.Count)
            throw new ArgumentException("Questions must have distinct IDs and items from the same topic edition.", nameof(questions));
        if (questions.Any(question => now < question.SourceUpdatedAt))
            throw new ArgumentException("A session cannot precede its source content.", nameof(now));
        var timestamp = now.ToUniversalTime();
        var session = new LearningTopicPracticeSession
        {
            Id = id,
            RequestId = requestId,
            LearningProfileId = profile.Id,
            LearningTopicId = topic.Id,
            LanguageId = language.Id,
            TargetLanguage = profile.TargetLanguage,
            ExplanationLanguage = profile.ExplanationLanguage,
            TopicVersion = topic.Version,
            QuestionCount = questions.Count,
            Status = LearningTopicPracticeSessionStatus.InProgress,
            Version = 1,
            CreatedAt = timestamp,
            UpdatedAt = timestamp
        };
        for (var position = 0; position < questions.Count; position++)
            session._items.Add(LearningTopicPracticeSessionItem.Create(id, position, questions[position], timestamp));
        return session;
    }

    public void Answer(long sessionItemId, int selectedOptionIndex, DateTimeOffset now)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sessionItemId);
        var timestamp = ValidateTimestamp(now);
        EnsureQuestionsLoaded();
        var item = _items.SingleOrDefault(question => question.Id == sessionItemId)
            ?? throw new ArgumentException("The question does not belong to this session.", nameof(sessionItemId));
        if (!item.ValidateAnswer(selectedOptionIndex)) return;
        if (Status != LearningTopicPracticeSessionStatus.InProgress)
            throw new InvalidOperationException("Only an in-progress session accepts new answers.");
        var change = FoundationContentValidation.Next(Version, UpdatedAt, timestamp);
        item.RecordAnswer(selectedOptionIndex, timestamp);
        if (_items.All(question => question.AnsweredAt is not null))
        {
            Status = LearningTopicPracticeSessionStatus.Completed;
            EndedAt = timestamp;
        }
        Version = change.Version;
        UpdatedAt = change.UpdatedAt;
    }

    public void Abandon(DateTimeOffset now)
    {
        var timestamp = ValidateTimestamp(now);
        if (Status == LearningTopicPracticeSessionStatus.Abandoned) return;
        if (Status == LearningTopicPracticeSessionStatus.Completed)
            throw new InvalidOperationException("A completed session cannot be abandoned.");
        var change = FoundationContentValidation.Next(Version, UpdatedAt, timestamp);
        Status = LearningTopicPracticeSessionStatus.Abandoned;
        EndedAt = change.UpdatedAt;
        Version = change.Version;
        UpdatedAt = change.UpdatedAt;
    }

    internal (int Answered, int Correct) CompletedResult()
    {
        EnsureQuestionsLoaded();
        if (Status != LearningTopicPracticeSessionStatus.Completed || _items.Any(item => item.AnsweredAt is null))
            throw new InvalidOperationException("Progress requires a fully answered, completed session.");
        return (_items.Count, _items.Count(item => item.IsCorrect == true));
    }

    internal void RecordProgress(DateTimeOffset now)
    {
        if (Status != LearningTopicPracticeSessionStatus.Completed || ProgressRecordedAt is not null)
            throw new InvalidOperationException("Progress can only be recorded once for a completed session.");
        var change = FoundationContentValidation.Next(Version, UpdatedAt, now);
        ProgressRecordedAt = change.UpdatedAt;
        Version = change.Version;
        UpdatedAt = change.UpdatedAt;
    }

    private void EnsureQuestionsLoaded()
    {
        if (_items.Count != QuestionCount)
            throw new InvalidOperationException("All session questions must be loaded before using its result.");
    }

    private DateTimeOffset ValidateTimestamp(DateTimeOffset now)
    {
        if (now < UpdatedAt) throw new ArgumentException("The event time cannot precede the previous update.", nameof(now));
        return now.ToUniversalTime();
    }
}
