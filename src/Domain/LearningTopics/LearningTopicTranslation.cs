using Domain.Common;

namespace Domain.LearningTopics;

public sealed class LearningTopicTranslation : Entity
{
    public const int NameMaxLength = 150;
    public const int IntroductionMaxLength = 4000;

    private LearningTopicTranslation()
    {
    }

    public long LearningTopicId { get; private init; }
    public string Locale { get; private init; } = null!;
    public string Name { get; private set; } = null!;
    public string Introduction { get; private set; } = null!;
    public long Version { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static LearningTopicTranslation Create(long id, long topicId, string locale, string name,
        string introduction, DateTimeOffset now)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(topicId);
        return new LearningTopicTranslation
        {
            Id = id,
            LearningTopicId = topicId,
            Locale = LanguageTag.Normalize(locale, nameof(locale)),
            Name = FoundationContentValidation.RequiredText(name, NameMaxLength, nameof(name)),
            Introduction = FoundationContentValidation.RequiredText(introduction, IntroductionMaxLength, nameof(introduction)),
            Version = 1,
            CreatedAt = now.ToUniversalTime(),
            UpdatedAt = now.ToUniversalTime()
        };
    }

    public void Update(string name, string introduction, DateTimeOffset now)
    {
        var title = FoundationContentValidation.RequiredText(name, NameMaxLength, nameof(name));
        var text = FoundationContentValidation.RequiredText(introduction, IntroductionMaxLength, nameof(introduction));
        var change = FoundationContentValidation.Next(Version, UpdatedAt, now);
        Name = title;
        Introduction = text;
        Version = change.Version;
        UpdatedAt = change.UpdatedAt;
    }
}
