using Application.Curriculum.Models;
using Domain.LearningLessons;

namespace Application.LearningLessons.Models;

public sealed record LearningLessonSessionSummaryDto(string Id, Guid RequestId, string LearningProfileId,
    string LearningLessonId, string LessonCode, string Title, string LanguageId, string TargetLanguage, string ExplanationLanguage,
    long LessonVersion, string ContentRevision, int ActivityCount, int CompletedActivityCount,
    LearningLessonSessionStatus Status, long Version, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt,
    DateTimeOffset? EndedAt, DateTimeOffset? ProgressRecordedAt)
{
    public static LearningLessonSessionSummaryDto From(LearningLessonSession session) => new(session.Id.ToString(), session.RequestId,
        session.LearningProfileId.ToString(), session.LearningLessonId.ToString(), session.LessonCode, session.Title,
        session.LanguageId.ToString(), session.TargetLanguage, session.ExplanationLanguage, session.LessonVersion,
        session.ContentRevision, session.ActivityCount, session.CompletedActivityCount, session.Status, session.Version,
        session.CreatedAt, session.UpdatedAt, session.EndedAt, session.ProgressRecordedAt);
}

public sealed record LearningLessonEvidenceDto(string ResultId, string? CharacterId, long Version, DateTimeOffset CompletedAt);

public sealed record LearningLessonSessionItemDto(string Id, string LearningLessonActivityId, string ActivityCode,
    Domain.Curriculum.LearningActivityKind Kind, int Position, long ActivityVersion, long SourceVersion, long? RelatedSourceVersion,
    string? TemplateId, long? TemplateVersion, LearningActivityBindingsDto Bindings, DateTimeOffset? CompletedAt,
    LearningLessonEvidenceDto? Evidence, LearningLessonActivityDto? CurrentActivity);

public sealed record LearningLessonSessionDto(LearningLessonSessionSummaryDto Session, string NativeTitle,
    string NativeObjective, string Objective, string? TranslationLocale, long? TranslationVersion,
    bool IsContentCurrent, string? CurrentContentRevision, string? NextItemId, IReadOnlyList<LearningLessonSessionItemDto> Items)
{
    public static LearningLessonSessionDto From(LearningLessonSession session, LearningLessonPlan? plan)
    {
        var activities = plan?.Activities.ToDictionary(row => row.Id);
        var revision = plan?.ContentRevision;
        return new(LearningLessonSessionSummaryDto.From(session), session.NativeTitle, session.NativeObjective,
            session.Objective, session.TranslationLocale, session.TranslationVersion,
            revision == session.ContentRevision, revision, session.NextItemId?.ToString(), session.Items.OrderBy(row => row.Position).Select(row =>
            {
                var proof = row.WritingPracticeSessionId ?? row.HandwritingAttemptId ?? row.GrammarPracticeSessionId ?? row.TopicPracticeSessionId ?? row.ListeningPracticeSessionId ?? row.ReadingPracticeSessionId;
                return new LearningLessonSessionItemDto(row.Id.ToString(), row.LearningLessonActivityId.ToString(), row.ActivityCode,
                    row.Kind, row.Position, row.ActivityVersion, row.SourceVersion, row.RelatedSourceVersion,
                    row.TemplateId?.ToString(), row.TemplateVersion,
                    new(row.WritingSystemId?.ToString(), row.WritingSystemItemId?.ToString(), row.PronunciationRuleId?.ToString(),
                        row.VocabularyEntryId?.ToString(), row.VocabularySenseId?.ToString(), row.GrammarPointId?.ToString(), row.LearningTopicId?.ToString(), row.ReadingPassageId?.ToString()),
                    row.CompletedAt, proof is null ? null : new(proof.Value.ToString(), row.HandwritingCharacterId?.ToString(), row.EvidenceVersion!.Value, row.EvidenceCompletedAt!.Value),
                    activities?.GetValueOrDefault(row.LearningLessonActivityId.ToString()));
            }).ToArray());
    }
}

public sealed record LearningLessonSessionPage(IReadOnlyList<LearningLessonSessionSummaryDto> Items, string? NextCursor);
public sealed record StartLearningLessonResult(LearningLessonSessionDto Session, bool IsCreated);
