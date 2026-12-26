using Domain.Common;
using Domain.Languages;
using Domain.LearningProfiles;
using Domain.Reading;

namespace Domain.ReadingPractice;

public sealed class ReadingPracticeSession : Entity
{
    public const int MinQuestions = 1;
    public const int MaxQuestions = 100;
    private readonly List<ReadingPracticeSessionItem> _items = [];

    private ReadingPracticeSession()
    {
    }

    public Guid RequestId { get; private init; }
    public long LearningProfileId { get; private init; }
    public long ReadingPassageId { get; private init; }
    public long LanguageId { get; private init; }
    public string TargetLanguage { get; private init; } = null!;
    public string ExplanationLanguage { get; private init; } = null!;
    public long PassageVersion { get; private init; }
    public string PassageCode { get; private init; } = null!;
    public string NativeTitle { get; private init; } = null!;
    public string Title { get; private init; } = null!;
    public string Body { get; private init; } = null!;
    public string? TranslatedBody { get; private init; }
    public string? Notes { get; private init; }
    public string? TranslationLocale { get; private init; }
    public long? TranslationVersion { get; private init; }
    public int QuestionCount { get; private init; }
    public ReadingPracticeSessionStatus Status { get; private set; }
    public DateTimeOffset? EndedAt { get; private set; }
    public DateTimeOffset? ProgressRecordedAt { get; private set; }
    public long Version { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public IReadOnlyCollection<ReadingPracticeSessionItem> Items => _items.AsReadOnly();
    public int AnsweredCount { get { EnsureQuestionsLoaded(); return _items.Count(item => item.AnsweredAt is not null); } }
    public int CorrectCount { get { EnsureQuestionsLoaded(); return _items.Count(item => item.IsCorrect == true); } }

    public static ReadingPracticeSession Create(long id, Guid requestId, LearningProfile profile, ReadingPassage passage,
        Language language, ReadingPassageTranslation? translation, IReadOnlyList<ReadingPracticeQuestion> questions, DateTimeOffset now)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        if (requestId == Guid.Empty) throw new ArgumentException("Request ID must not be empty.", nameof(requestId));
        ReadingPracticeScope.Validate(profile, passage, language, now);
        if (translation is not null)
        {
            if (translation.ReadingPassageId != passage.Id || translation.PassageVersion != passage.Version ||
                !ReadingPracticeScope.SupportsLocale(profile.ExplanationLanguage, translation.Locale))
                throw new ArgumentException("The passage translation must match the passage edition and requested locale or English fallback.", nameof(translation));
            if (now < translation.UpdatedAt)
                throw new ArgumentException("A session cannot precede its passage translation.", nameof(now));
        }
        ArgumentNullException.ThrowIfNull(questions);
        if (questions.Count is < MinQuestions or > MaxQuestions)
            throw new ArgumentException($"A session must have {MinQuestions} to {MaxQuestions} questions.", nameof(questions));
        if (questions.Any(question => question is null || question.ReadingPassageId != passage.Id || question.LanguageId != language.Id ||
                question.PassageVersion != passage.Version || !ReadingPracticeScope.SupportsLocale(profile.ExplanationLanguage, question.TranslationLocale)) ||
            questions.Select(question => question.Id).Append(id).Distinct().Count() != questions.Count + 1 ||
            questions.Select(question => question.ReadingQuestionId).Distinct().Count() != questions.Count)
            throw new ArgumentException("Questions must have distinct IDs and items from the same passage edition.", nameof(questions));
        if (questions.Any(question => now < question.SourceUpdatedAt))
            throw new ArgumentException("A session cannot precede its source content.", nameof(now));
        var timestamp = now.ToUniversalTime();
        var session = new ReadingPracticeSession
        {
            Id = id,
            RequestId = requestId,
            LearningProfileId = profile.Id,
            ReadingPassageId = passage.Id,
            LanguageId = language.Id,
            TargetLanguage = profile.TargetLanguage,
            ExplanationLanguage = profile.ExplanationLanguage,
            PassageVersion = passage.Version,
            PassageCode = passage.Code,
            NativeTitle = passage.Title,
            Title = translation?.Title ?? passage.Title,
            Body = passage.Body,
            TranslatedBody = translation?.Body,
            Notes = translation?.Notes,
            TranslationLocale = translation?.Locale,
            TranslationVersion = translation?.Version,
            QuestionCount = questions.Count,
            Status = ReadingPracticeSessionStatus.InProgress,
            Version = 1,
            CreatedAt = timestamp,
            UpdatedAt = timestamp
        };
        for (var position = 0; position < questions.Count; position++)
            session._items.Add(ReadingPracticeSessionItem.Create(id, position, questions[position], timestamp));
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
        if (Status != ReadingPracticeSessionStatus.InProgress)
            throw new InvalidOperationException("Only an in-progress session accepts new answers.");
        var change = FoundationContentValidation.Next(Version, UpdatedAt, timestamp);
        item.RecordAnswer(selectedOptionIndex, timestamp);
        if (_items.All(question => question.AnsweredAt is not null))
        {
            Status = ReadingPracticeSessionStatus.Completed;
            EndedAt = timestamp;
        }
        Version = change.Version;
        UpdatedAt = change.UpdatedAt;
    }

    public void Abandon(DateTimeOffset now)
    {
        var timestamp = ValidateTimestamp(now);
        if (Status == ReadingPracticeSessionStatus.Abandoned) return;
        if (Status == ReadingPracticeSessionStatus.Completed)
            throw new InvalidOperationException("A completed session cannot be abandoned.");
        var change = FoundationContentValidation.Next(Version, UpdatedAt, timestamp);
        Status = ReadingPracticeSessionStatus.Abandoned;
        EndedAt = change.UpdatedAt;
        Version = change.Version;
        UpdatedAt = change.UpdatedAt;
    }

    internal (int Answered, int Correct) CompletedResult()
    {
        EnsureQuestionsLoaded();
        if (Status != ReadingPracticeSessionStatus.Completed || _items.Any(item => item.AnsweredAt is null))
            throw new InvalidOperationException("Progress requires a fully answered, completed session.");
        return (_items.Count, _items.Count(item => item.IsCorrect == true));
    }

    internal void RecordProgress(DateTimeOffset now)
    {
        if (Status != ReadingPracticeSessionStatus.Completed || ProgressRecordedAt is not null)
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
