using Domain.Common;

namespace Domain.Curriculum;

public sealed class LearningLessonActivity : Entity
{
    public const int CodeMaxLength = 64;

    private LearningLessonActivity() { }

    public long LearningLessonId { get; private init; }
    public long LanguageId { get; private init; }
    public string Code { get; private init; } = null!;
    public LearningActivityKind Kind { get; private init; }
    public long? WritingSystemId { get; private init; }
    public long? WritingSystemItemId { get; private init; }
    public long? PronunciationRuleId { get; private init; }
    public long? VocabularyEntryId { get; private init; }
    public long? VocabularySenseId { get; private init; }
    public long? GrammarPointId { get; private init; }
    public long? LearningTopicId { get; private init; }
    public long? ReadingPassageId { get; private init; }
    public bool IsPublished { get; private set; }
    public int SortOrder { get; private set; }
    public long Version { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static LearningLessonActivity Create(long id, LearningLesson lesson, string code, LearningActivitySource source,
        bool isPublished, int sortOrder, DateTimeOffset now)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentNullException.ThrowIfNull(lesson);
        ArgumentNullException.ThrowIfNull(source);
        if (source.LanguageId != lesson.LanguageId) throw new ArgumentException("Activity source must match the lesson's language.", nameof(source));
        if (now < lesson.UpdatedAt || now < source.UpdatedAt) throw new ArgumentException("Creation cannot precede the lesson or source update.", nameof(now));
        ArgumentOutOfRangeException.ThrowIfNegative(sortOrder);
        var stableCode = FoundationContentValidation.Code(code, nameof(code));
        var timestamp = now.ToUniversalTime();
        return new LearningLessonActivity
        {
            Id = id,
            LearningLessonId = lesson.Id,
            LanguageId = lesson.LanguageId,
            Code = stableCode,
            Kind = source.Kind,
            WritingSystemId = source.WritingSystemId,
            WritingSystemItemId = source.WritingSystemItemId,
            PronunciationRuleId = source.PronunciationRuleId,
            VocabularyEntryId = source.VocabularyEntryId,
            VocabularySenseId = source.VocabularySenseId,
            GrammarPointId = source.GrammarPointId,
            LearningTopicId = source.LearningTopicId,
            ReadingPassageId = source.ReadingPassageId,
            IsPublished = isPublished,
            SortOrder = sortOrder,
            Version = 1,
            CreatedAt = timestamp,
            UpdatedAt = timestamp
        };
    }

    public void Update(bool isPublished, int sortOrder, DateTimeOffset now)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(sortOrder);
        var change = FoundationContentValidation.Next(Version, UpdatedAt, now);
        IsPublished = isPublished;
        SortOrder = sortOrder;
        Version = change.Version;
        UpdatedAt = change.UpdatedAt;
    }
}
