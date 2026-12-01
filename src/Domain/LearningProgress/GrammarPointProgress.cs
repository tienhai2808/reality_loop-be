using Domain.Common;
using Domain.Grammar;
using Domain.Languages;
using Domain.LearningProfiles;

namespace Domain.LearningProgress;

public sealed class GrammarPointProgress : Entity
{
    private GrammarPointProgress()
    {
    }

    public long LearningProfileId { get; private init; }
    public long GrammarPointId { get; private init; }
    public GrammarPointProgressStatus Status { get; private set; }
    public DateTimeOffset LastStudiedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }
    public long Version { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset UpdatedAt { get; private set; }

    // The caller supplies a Snowflake ID and the grammar point's catalog ancestry.
    // A missing row represents a point the learner has not started.
    public static GrammarPointProgress Create(long id, LearningProfile learningProfile,
        GrammarPoint grammarPoint, Language language, DateTimeOffset now)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentNullException.ThrowIfNull(learningProfile);
        ArgumentNullException.ThrowIfNull(grammarPoint);
        ArgumentNullException.ThrowIfNull(language);
        if (grammarPoint.LanguageId != language.Id || learningProfile.TargetLanguage != language.Code)
            throw new ArgumentException("The grammar point must belong to the learning profile's target language.", nameof(grammarPoint));
        if (!grammarPoint.IsPublished || !language.IsEnabled)
            throw new ArgumentException("Learning requires a published grammar point and an enabled language.", nameof(grammarPoint));
        var timestamp = now.ToUniversalTime();

        return new GrammarPointProgress
        {
            Id = id,
            LearningProfileId = learningProfile.Id,
            GrammarPointId = grammarPoint.Id,
            Status = GrammarPointProgressStatus.Learning,
            LastStudiedAt = timestamp,
            Version = 1,
            CreatedAt = timestamp,
            UpdatedAt = timestamp
        };
    }

    public void RecordStudy(DateTimeOffset now)
    {
        var timestamp = ValidateTimestamp(now);
        if (LastStudiedAt == timestamp) return;
        var change = FoundationContentValidation.Next(Version, UpdatedAt, timestamp);

        LastStudiedAt = change.UpdatedAt;
        UpdatedAt = change.UpdatedAt;
        Version = change.Version;
    }

    public void MarkCompleted(DateTimeOffset now)
    {
        var timestamp = ValidateTimestamp(now);
        if (Status == GrammarPointProgressStatus.Completed) return;
        var change = FoundationContentValidation.Next(Version, UpdatedAt, timestamp);

        Status = GrammarPointProgressStatus.Completed;
        CompletedAt = change.UpdatedAt;
        LastStudiedAt = change.UpdatedAt;
        UpdatedAt = change.UpdatedAt;
        Version = change.Version;
    }

    public void RestartLearning(DateTimeOffset now)
    {
        var timestamp = ValidateTimestamp(now);
        if (Status == GrammarPointProgressStatus.Learning) return;
        var change = FoundationContentValidation.Next(Version, UpdatedAt, timestamp);

        Status = GrammarPointProgressStatus.Learning;
        CompletedAt = null;
        LastStudiedAt = change.UpdatedAt;
        UpdatedAt = change.UpdatedAt;
        Version = change.Version;
    }

    private DateTimeOffset ValidateTimestamp(DateTimeOffset now)
    {
        if (now < UpdatedAt)
            throw new ArgumentException("The study time cannot precede the previous update.", nameof(now));
        return now.ToUniversalTime();
    }
}
