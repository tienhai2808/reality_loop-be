using Domain.Curriculum;
using Domain.GrammarPractice;
using Domain.Handwriting;
using Domain.LearningTopicPractice;
using Domain.ListeningPractice;
using Domain.ReadingPractice;
using Domain.WritingSystemPractice;

namespace Domain.LearningLessons;

// Constructed from persisted module results by the backend, never deserialized from client input.
public sealed class LearningLessonPracticeEvidence
{
    private LearningLessonPracticeEvidence(LearningActivityKind kind, long id, long profileId, long sourceId,
        long version, DateTimeOffset startedAt, DateTimeOffset endedAt, long? sourceVersion = null,
        long? characterId = null, long? templateId = null)
    {
        Kind = kind; Id = id; LearningProfileId = profileId; SourceId = sourceId;
        Version = version; StartedAt = startedAt; EndedAt = endedAt;
        SourceVersion = sourceVersion; CharacterId = characterId; TemplateId = templateId;
    }

    public LearningActivityKind Kind { get; }
    public long Id { get; }
    public long LearningProfileId { get; }
    public long SourceId { get; }
    public long Version { get; }
    public long? SourceVersion { get; }
    public long? CharacterId { get; }
    public long? TemplateId { get; }
    public DateTimeOffset StartedAt { get; }
    public DateTimeOffset EndedAt { get; }

    public static LearningLessonPracticeEvidence From(WritingSystemPracticeSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        Complete(session.Status == WritingSystemPracticeSessionStatus.Completed, session.QuestionCount,
            session.Items.Count, session.Items.Count(row => row.AnsweredAt is not null));
        return new(LearningActivityKind.WritingSystemPractice, session.Id, session.LearningProfileId,
            session.WritingSystemId, session.Version, session.CreatedAt, session.EndedAt!.Value);
    }

    public static LearningLessonPracticeEvidence From(GrammarPracticeSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        Complete(session.Status == GrammarPracticeSessionStatus.Completed && session.GrammarPointId is not null,
            session.QuestionCount, session.Items.Count, session.Items.Count(row => row.AnsweredAt is not null));
        if (session.Items.Any(row => row.GrammarPointId != session.GrammarPointId))
            throw new ArgumentException("A grammar result must target the selected point.", nameof(session));
        return new(LearningActivityKind.GrammarPractice, session.Id, session.LearningProfileId,
            session.GrammarPointId!.Value, session.Version, session.CreatedAt, session.EndedAt!.Value);
    }

    public static LearningLessonPracticeEvidence From(LearningTopicPracticeSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        Complete(session.Status == LearningTopicPracticeSessionStatus.Completed, session.QuestionCount, session.Items.Count, session.AnsweredCount);
        return new(LearningActivityKind.LearningTopicPractice, session.Id, session.LearningProfileId,
            session.LearningTopicId, session.Version, session.CreatedAt, session.EndedAt!.Value, session.TopicVersion);
    }

    public static LearningLessonPracticeEvidence From(ListeningPracticeSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        Complete(session.Status == ListeningPracticeSessionStatus.Completed, session.QuestionCount, session.Items.Count, session.AnsweredCount);
        return new(LearningActivityKind.ListeningPractice, session.Id, session.LearningProfileId,
            session.LearningTopicId, session.Version, session.CreatedAt, session.EndedAt!.Value, session.TopicVersion);
    }

    public static LearningLessonPracticeEvidence From(ReadingPracticeSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        Complete(session.Status == ReadingPracticeSessionStatus.Completed, session.QuestionCount, session.Items.Count, session.AnsweredCount);
        return new(LearningActivityKind.ReadingPractice, session.Id, session.LearningProfileId,
            session.ReadingPassageId, session.Version, session.CreatedAt, session.EndedAt!.Value, session.PassageVersion);
    }

    public static LearningLessonPracticeEvidence From(HandwritingPracticeAttempt attempt, long characterId)
    {
        ArgumentNullException.ThrowIfNull(attempt);
        if (attempt.Characters.Count != attempt.CharacterCount)
            throw new InvalidOperationException("All graded characters must be loaded.");
        var character = attempt.Characters.SingleOrDefault(row => row.Id == characterId)
            ?? throw new ArgumentException("The character must belong to the graded attempt.", nameof(characterId));
        if (!character.Feedback.Passed) throw new InvalidOperationException("Handwriting completion requires a passing character.");
        return new(LearningActivityKind.HandwritingPractice, attempt.Id, attempt.LearningProfileId,
            attempt.WritingSystemId, attempt.Version, attempt.CreatedAt, attempt.CreatedAt,
            characterId: character.Id, templateId: character.TemplateId);
    }

    // Scalar projection of backend-owned rows, avoiding loading question bodies/drawings just to credit completion.
    public static LearningLessonPracticeEvidence FromCompletedProjection(LearningActivityKind kind, long id, long profileId,
        long sourceId, long version, DateTimeOffset startedAt, DateTimeOffset? endedAt, bool completed,
        int expectedCount, int actualCount, int answeredCount, long? sourceVersion = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id); ArgumentOutOfRangeException.ThrowIfNegativeOrZero(profileId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sourceId); ArgumentOutOfRangeException.ThrowIfNegativeOrZero(version);
        if (kind is not (LearningActivityKind.WritingSystemPractice or LearningActivityKind.GrammarPractice or LearningActivityKind.LearningTopicPractice
            or LearningActivityKind.ListeningPractice or LearningActivityKind.ReadingPractice)) throw new ArgumentOutOfRangeException(nameof(kind));
        if (endedAt is null || endedAt < startedAt) throw new InvalidOperationException("Only a completed result has a valid end time.");
        if (kind is LearningActivityKind.LearningTopicPractice or LearningActivityKind.ListeningPractice or LearningActivityKind.ReadingPractice)
            if (sourceVersion is null or <= 0) throw new ArgumentException("This module result requires its source version.");
        Complete(completed, expectedCount, actualCount, answeredCount);
        return new(kind, id, profileId, sourceId, version, startedAt, endedAt.Value, sourceVersion);
    }

    public static LearningLessonPracticeEvidence FromGradedProjection(long attemptId, long profileId, long systemId,
        long version, DateTimeOffset createdAt, int expectedCharacters, int actualCharacters, long characterId,
        long templateId, HandwritingFeedback feedback)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(attemptId); ArgumentOutOfRangeException.ThrowIfNegativeOrZero(profileId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(systemId); ArgumentOutOfRangeException.ThrowIfNegativeOrZero(version);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(characterId); ArgumentOutOfRangeException.ThrowIfNegativeOrZero(templateId);
        ArgumentNullException.ThrowIfNull(feedback);
        if (expectedCharacters is < 1 or > HandwritingPracticeAttempt.MaxCharacters || expectedCharacters != actualCharacters || !feedback.Passed)
            throw new InvalidOperationException("Handwriting completion requires a passing character from a fully persisted attempt.");
        return new(LearningActivityKind.HandwritingPractice, attemptId, profileId, systemId, version, createdAt, createdAt,
            characterId: characterId, templateId: templateId);
    }

    private static void Complete(bool completed, int expected, int loaded, int answered)
    {
        if (!completed || expected <= 0 || loaded != expected || answered != expected)
            throw new InvalidOperationException("Evidence requires a completed module session with every answered question loaded.");
    }
}
