using Domain.Common;
using Domain.Pronunciation;

namespace Domain.LearningTopics;

public sealed class LearningTopicRule : Entity
{
    private LearningTopicRule()
    {
    }

    public long LearningTopicId { get; private init; }
    public long PronunciationRuleId { get; private init; }
    public int SortOrder { get; private init; }
    public long Version { get; private init; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset UpdatedAt { get; private init; }

    public static LearningTopicRule Create(long id, LearningTopic topic, PronunciationRule rule, int sortOrder, DateTimeOffset now)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentNullException.ThrowIfNull(topic);
        ArgumentNullException.ThrowIfNull(rule);
        if (topic.LanguageId != rule.LanguageId)
            throw new ArgumentException("Topic and pronunciation rule must belong to the same language.");
        ArgumentOutOfRangeException.ThrowIfNegative(sortOrder);
        return new LearningTopicRule
        {
            Id = id,
            LearningTopicId = topic.Id,
            PronunciationRuleId = rule.Id,
            SortOrder = sortOrder,
            Version = 1,
            CreatedAt = now.ToUniversalTime(),
            UpdatedAt = now.ToUniversalTime()
        };
    }
}
