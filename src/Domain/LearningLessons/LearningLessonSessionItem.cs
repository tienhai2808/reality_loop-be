using Domain.Common;
using Domain.Curriculum;

namespace Domain.LearningLessons;

public sealed class LearningLessonSessionItem : Entity
{
    private LearningLessonSessionItem() { }
    public long SessionId { get; private init; }
    public long LearningProfileId { get; private init; }
    public long LearningLessonId { get; private init; }
    public long LanguageId { get; private init; }
    public long LearningLessonActivityId { get; private init; }
    public long ActivityVersion { get; private init; }
    public int Position { get; private init; }
    public string ActivityCode { get; private init; } = null!;
    public LearningActivityKind Kind { get; private init; }
    public long SourceVersion { get; private init; }
    public long? RelatedSourceVersion { get; private init; }
    public long? TemplateId { get; private init; }
    public long? TemplateVersion { get; private init; }
    public long? WritingSystemId { get; private init; }
    public long? WritingSystemItemId { get; private init; }
    public long? PronunciationRuleId { get; private init; }
    public long? VocabularyEntryId { get; private init; }
    public long? VocabularySenseId { get; private init; }
    public long? GrammarPointId { get; private init; }
    public long? LearningTopicId { get; private init; }
    public long? ReadingPassageId { get; private init; }
    public long? WritingPracticeSessionId { get; private set; }
    public long? HandwritingAttemptId { get; private set; }
    public long? HandwritingCharacterId { get; private set; }
    public long? GrammarPracticeSessionId { get; private set; }
    public long? TopicPracticeSessionId { get; private set; }
    public long? ListeningPracticeSessionId { get; private set; }
    public long? ReadingPracticeSessionId { get; private set; }
    public long? EvidenceVersion { get; private set; }
    public DateTimeOffset? EvidenceCompletedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }
    public long Version { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset UpdatedAt { get; private set; }

    internal static LearningLessonSessionItem Create(LearningLessonSession session, int position, LearningLessonActivitySnapshot snapshot, DateTimeOffset now) => new()
    {
        Id = snapshot.Id, SessionId = session.Id, LearningProfileId = session.LearningProfileId,
        LearningLessonId = session.LearningLessonId, LanguageId = session.LanguageId,
        LearningLessonActivityId = snapshot.LearningLessonActivityId, ActivityVersion = snapshot.ActivityVersion,
        Position = position, ActivityCode = snapshot.Code, Kind = snapshot.Kind,
        SourceVersion = snapshot.Source.Version, RelatedSourceVersion = snapshot.Source.RelatedVersion,
        TemplateId = snapshot.TemplateId, TemplateVersion = snapshot.TemplateVersion,
        WritingSystemId = snapshot.Source.WritingSystemId,
        WritingSystemItemId = snapshot.Source.WritingSystemItemId,
        PronunciationRuleId = snapshot.Source.PronunciationRuleId,
        VocabularyEntryId = snapshot.Source.VocabularyEntryId,
        VocabularySenseId = snapshot.Source.VocabularySenseId,
        GrammarPointId = snapshot.Source.GrammarPointId,
        LearningTopicId = snapshot.Source.LearningTopicId,
        ReadingPassageId = snapshot.Source.ReadingPassageId,
        Version = 1, CreatedAt = now, UpdatedAt = now
    };

    internal bool ValidateCompletion(LearningLessonPracticeEvidence? evidence, DateTimeOffset sessionStartedAt, DateTimeOffset now)
    {
        if (now < UpdatedAt) throw new ArgumentException("Item completion cannot be backdated.", nameof(now));
        var study = Kind is LearningActivityKind.WritingSystemStudy or LearningActivityKind.PronunciationStudy or LearningActivityKind.VocabularyStudy
            or LearningActivityKind.GrammarStudy or LearningActivityKind.LearningTopicStudy or LearningActivityKind.ReadingStudy;
        if (study)
        {
            if (evidence is not null) throw new ArgumentException("Study activities use acknowledgement rather than practice evidence.", nameof(evidence));
            return CompletedAt is null;
        }
        if (evidence is null) throw new ArgumentException("Practice activities require a server-verified module result.", nameof(evidence));
        var sourceId = Kind switch
        {
            LearningActivityKind.WritingSystemPractice or LearningActivityKind.HandwritingPractice => WritingSystemId,
            LearningActivityKind.GrammarPractice => GrammarPointId,
            LearningActivityKind.LearningTopicPractice or LearningActivityKind.ListeningPractice => LearningTopicId,
            LearningActivityKind.ReadingPractice => ReadingPassageId,
            _ => throw new InvalidOperationException("Unsupported lesson activity kind.")
        };
        if (evidence.Kind != Kind || evidence.LearningProfileId != LearningProfileId || evidence.SourceId != sourceId ||
            (evidence.SourceVersion.HasValue && evidence.SourceVersion != SourceVersion) ||
            (Kind == LearningActivityKind.HandwritingPractice && evidence.TemplateId != TemplateId))
            throw new ArgumentException("The module result must match this profile, activity kind and source edition.", nameof(evidence));
        if (evidence.StartedAt < sessionStartedAt || evidence.EndedAt < evidence.StartedAt || evidence.EndedAt > now)
            throw new ArgumentException("Evidence must be produced during this lesson, before it is recorded.", nameof(evidence));
        if (CompletedAt is null) return true;
        var proofId = WritingPracticeSessionId ?? HandwritingAttemptId ?? GrammarPracticeSessionId ?? TopicPracticeSessionId ?? ListeningPracticeSessionId ?? ReadingPracticeSessionId;
        if (proofId == evidence.Id && HandwritingCharacterId == evidence.CharacterId) return false;
        throw new InvalidOperationException("A completed activity cannot be replaced with another result.");
    }

    internal bool Uses(LearningLessonPracticeEvidence evidence)
    {
        if (Kind != evidence.Kind) return false;
        var proofId = WritingPracticeSessionId ?? HandwritingAttemptId ?? GrammarPracticeSessionId ?? TopicPracticeSessionId ?? ListeningPracticeSessionId ?? ReadingPracticeSessionId;
        return proofId == evidence.Id && HandwritingCharacterId == evidence.CharacterId;
    }

    internal void RecordCompletion(LearningLessonPracticeEvidence? evidence, DateTimeOffset now)
    {
        var change = FoundationContentValidation.Next(Version, UpdatedAt, now);
        if (evidence is not null)
        {
            switch (Kind)
            {
                case LearningActivityKind.WritingSystemPractice: WritingPracticeSessionId = evidence.Id; break;
                case LearningActivityKind.HandwritingPractice: HandwritingAttemptId = evidence.Id; HandwritingCharacterId = evidence.CharacterId; break;
                case LearningActivityKind.GrammarPractice: GrammarPracticeSessionId = evidence.Id; break;
                case LearningActivityKind.LearningTopicPractice: TopicPracticeSessionId = evidence.Id; break;
                case LearningActivityKind.ListeningPractice: ListeningPracticeSessionId = evidence.Id; break;
                case LearningActivityKind.ReadingPractice: ReadingPracticeSessionId = evidence.Id; break;
            }
            EvidenceVersion = evidence.Version; EvidenceCompletedAt = evidence.EndedAt;
        }
        CompletedAt = change.UpdatedAt; Version = change.Version; UpdatedAt = change.UpdatedAt;
    }
}
