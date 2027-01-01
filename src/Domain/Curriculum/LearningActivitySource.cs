using Domain.Grammar;
using Domain.LearningTopics;
using Domain.Pronunciation;
using Domain.Reading;
using Domain.Vocabulary;
using Domain.WritingSystems;

namespace Domain.Curriculum;

// Validated immutable input for a lesson activity's typed catalog references.
public sealed class LearningActivitySource
{
    private LearningActivitySource(LearningActivityKind kind, long languageId, DateTimeOffset updatedAt)
    {
        Kind = kind;
        LanguageId = languageId;
        UpdatedAt = updatedAt;
    }

    public LearningActivityKind Kind { get; }
    public long LanguageId { get; }
    public DateTimeOffset UpdatedAt { get; }
    public long Version { get; private init; }
    public long? RelatedVersion { get; private init; }
    public bool IsPublished { get; private init; }
    public string? Symbol { get; private init; }
    public long? WritingSystemId { get; private init; }
    public long? WritingSystemItemId { get; private init; }
    public long? PronunciationRuleId { get; private init; }
    public long? VocabularyEntryId { get; private init; }
    public long? VocabularySenseId { get; private init; }
    public long? GrammarPointId { get; private init; }
    public long? LearningTopicId { get; private init; }
    public long? ReadingPassageId { get; private init; }

    public static LearningActivitySource ForWritingSystem(WritingSystem source, LearningActivityKind kind)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (kind is not (LearningActivityKind.WritingSystemStudy or LearningActivityKind.WritingSystemPractice))
            throw new ArgumentOutOfRangeException(nameof(kind));
        return new(kind, source.LanguageId, source.UpdatedAt) { WritingSystemId = source.Id, Version = source.Version, IsPublished = source.IsPublished };
    }

    public static LearningActivitySource ForHandwriting(WritingSystem system, WritingSystemItem item)
    {
        ArgumentNullException.ThrowIfNull(system);
        ArgumentNullException.ThrowIfNull(item);
        if (item.WritingSystemId != system.Id) throw new ArgumentException("The character must belong to the writing system.", nameof(item));
        return new(LearningActivityKind.HandwritingPractice, system.LanguageId, new[] { system.UpdatedAt, item.UpdatedAt }.Max())
            { WritingSystemId = system.Id, WritingSystemItemId = item.Id, Version = system.Version, RelatedVersion = item.Version, Symbol = item.Symbol, IsPublished = system.IsPublished };
    }

    public static LearningActivitySource ForPronunciation(PronunciationRule source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new(LearningActivityKind.PronunciationStudy, source.LanguageId, source.UpdatedAt) { PronunciationRuleId = source.Id, Version = source.Version, IsPublished = source.IsPublished };
    }

    public static LearningActivitySource ForVocabulary(VocabularyEntry entry, VocabularySense sense)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(sense);
        if (sense.VocabularyEntryId != entry.Id) throw new ArgumentException("The meaning must belong to the vocabulary entry.", nameof(sense));
        return new(LearningActivityKind.VocabularyStudy, entry.LanguageId, new[] { entry.UpdatedAt, sense.UpdatedAt }.Max())
            { VocabularyEntryId = entry.Id, VocabularySenseId = sense.Id, Version = entry.Version, RelatedVersion = sense.Version, IsPublished = entry.IsPublished };
    }

    public static LearningActivitySource ForGrammar(GrammarPoint source, LearningActivityKind kind)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (kind is not (LearningActivityKind.GrammarStudy or LearningActivityKind.GrammarPractice))
            throw new ArgumentOutOfRangeException(nameof(kind));
        return new(kind, source.LanguageId, source.UpdatedAt) { GrammarPointId = source.Id, Version = source.Version, IsPublished = source.IsPublished };
    }

    public static LearningActivitySource ForTopic(LearningTopic source, LearningActivityKind kind)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (kind is not (LearningActivityKind.LearningTopicStudy or LearningActivityKind.LearningTopicPractice or LearningActivityKind.ListeningPractice))
            throw new ArgumentOutOfRangeException(nameof(kind));
        return new(kind, source.LanguageId, source.UpdatedAt) { LearningTopicId = source.Id, Version = source.Version, IsPublished = source.IsPublished };
    }

    public static LearningActivitySource ForReading(ReadingPassage source, LearningActivityKind kind)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (kind is not (LearningActivityKind.ReadingStudy or LearningActivityKind.ReadingPractice))
            throw new ArgumentOutOfRangeException(nameof(kind));
        return new(kind, source.LanguageId, source.UpdatedAt) { ReadingPassageId = source.Id, Version = source.Version, IsPublished = source.IsPublished };
    }
    internal static LearningActivitySource Capture(LearningLessonActivity activity, long version, long? relatedVersion, DateTimeOffset updatedAt)
    {
        if (!activity.IsPublished || version <= 0 ||
            ((activity.Kind is LearningActivityKind.HandwritingPractice or LearningActivityKind.VocabularyStudy) != relatedVersion.HasValue) || relatedVersion <= 0)
            throw new ArgumentException("A published catalog projection needs valid source editions.");
        return new(activity.Kind, activity.LanguageId, updatedAt.ToUniversalTime())
        {
            Version = version, RelatedVersion = relatedVersion, IsPublished = true,
            WritingSystemId = activity.WritingSystemId, WritingSystemItemId = activity.WritingSystemItemId,
            PronunciationRuleId = activity.PronunciationRuleId, VocabularyEntryId = activity.VocabularyEntryId,
            VocabularySenseId = activity.VocabularySenseId, GrammarPointId = activity.GrammarPointId,
            LearningTopicId = activity.LearningTopicId, ReadingPassageId = activity.ReadingPassageId
        };
    }

}
