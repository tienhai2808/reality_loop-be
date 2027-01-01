using Domain.Curriculum;
using Domain.GrammarPractice;
using Domain.LearningLessons;
using Domain.LearningTopicPractice;
using Domain.ListeningPractice;
using Domain.ReadingPractice;
using Domain.WritingSystemPractice;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

internal sealed partial class LearningLessonRepository
{
    private sealed class EvidenceRow
    {
        public long Id { get; init; }
        public long ProfileId { get; init; }
        public long SourceId { get; init; }
        public long Version { get; init; }
        public long? SourceVersion { get; init; }
        public DateTimeOffset CreatedAt { get; init; }
        public DateTimeOffset? EndedAt { get; init; }
        public bool Completed { get; init; }
        public int Expected { get; init; }
        public int Actual { get; init; }
        public int Answered { get; init; }
    }

    public async Task<LearningLessonPracticeEvidence?> GetEvidenceAsync(long userId, LearningLessonSessionItem item,
        long resultId, long? characterId, CancellationToken ct)
    {
        var profiles = db.LearningProfiles.AsNoTracking().Where(profile => profile.Id == item.LearningProfileId && profile.UserId == userId);
        if (item.Kind == LearningActivityKind.HandwritingPractice)
        {
            var row = await (
                from attempt in db.HandwritingPracticeAttempts.AsNoTracking()
                join profile in profiles on attempt.LearningProfileId equals profile.Id
                join character in db.HandwritingPracticeCharacters.AsNoTracking() on attempt.Id equals character.AttemptId
                where attempt.Id == resultId && character.Id == characterId
                select new { attempt.Id, attempt.LearningProfileId, attempt.WritingSystemId, attempt.Version, attempt.CreatedAt,
                    attempt.CharacterCount, Actual = attempt.Characters.Count, CharacterId = character.Id, character.TemplateId, character.Feedback }
            ).SingleOrDefaultAsync(ct);
            return row is null ? null : LearningLessonPracticeEvidence.FromGradedProjection(row.Id, row.LearningProfileId,
                row.WritingSystemId, row.Version, row.CreatedAt, row.CharacterCount, row.Actual, row.CharacterId, row.TemplateId, row.Feedback);
        }
        IQueryable<EvidenceRow> query = item.Kind switch
        {
            LearningActivityKind.WritingSystemPractice =>
                from session in db.WritingSystemPracticeSessions.AsNoTracking()
                join profile in profiles on session.LearningProfileId equals profile.Id
                where session.Id == resultId
                select new EvidenceRow { Id = session.Id, ProfileId = session.LearningProfileId, SourceId = session.WritingSystemId,
                    Version = session.Version, CreatedAt = session.CreatedAt, EndedAt = session.EndedAt,
                    Completed = session.Status == WritingSystemPracticeSessionStatus.Completed, Expected = session.QuestionCount,
                    Actual = session.Items.Count, Answered = session.Items.Count(row => row.AnsweredAt != null) },
            LearningActivityKind.GrammarPractice =>
                from session in db.GrammarPracticeSessions.AsNoTracking()
                join profile in profiles on session.LearningProfileId equals profile.Id
                where session.Id == resultId && session.GrammarPointId != null
                select new EvidenceRow { Id = session.Id, ProfileId = session.LearningProfileId, SourceId = session.GrammarPointId!.Value,
                    Version = session.Version, CreatedAt = session.CreatedAt, EndedAt = session.EndedAt,
                    Completed = session.Status == GrammarPracticeSessionStatus.Completed, Expected = session.QuestionCount,
                    Actual = session.Items.Count, Answered = session.Items.Count(row => row.AnsweredAt != null && row.GrammarPointId == session.GrammarPointId) },
            LearningActivityKind.LearningTopicPractice =>
                from session in db.LearningTopicPracticeSessions.AsNoTracking()
                join profile in profiles on session.LearningProfileId equals profile.Id
                where session.Id == resultId
                select new EvidenceRow { Id = session.Id, ProfileId = session.LearningProfileId, SourceId = session.LearningTopicId,
                    Version = session.Version, SourceVersion = session.TopicVersion, CreatedAt = session.CreatedAt, EndedAt = session.EndedAt,
                    Completed = session.Status == LearningTopicPracticeSessionStatus.Completed, Expected = session.QuestionCount,
                    Actual = session.Items.Count, Answered = session.Items.Count(row => row.AnsweredAt != null) },
            LearningActivityKind.ListeningPractice =>
                from session in db.ListeningPracticeSessions.AsNoTracking()
                join profile in profiles on session.LearningProfileId equals profile.Id
                where session.Id == resultId
                select new EvidenceRow { Id = session.Id, ProfileId = session.LearningProfileId, SourceId = session.LearningTopicId,
                    Version = session.Version, SourceVersion = session.TopicVersion, CreatedAt = session.CreatedAt, EndedAt = session.EndedAt,
                    Completed = session.Status == ListeningPracticeSessionStatus.Completed, Expected = session.QuestionCount,
                    Actual = session.Items.Count, Answered = session.Items.Count(row => row.AnsweredAt != null) },
            LearningActivityKind.ReadingPractice =>
                from session in db.ReadingPracticeSessions.AsNoTracking()
                join profile in profiles on session.LearningProfileId equals profile.Id
                where session.Id == resultId
                select new EvidenceRow { Id = session.Id, ProfileId = session.LearningProfileId, SourceId = session.ReadingPassageId,
                    Version = session.Version, SourceVersion = session.PassageVersion, CreatedAt = session.CreatedAt, EndedAt = session.EndedAt,
                    Completed = session.Status == ReadingPracticeSessionStatus.Completed, Expected = session.QuestionCount,
                    Actual = session.Items.Count, Answered = session.Items.Count(row => row.AnsweredAt != null) },
            _ => throw new InvalidOperationException("Study activities have no module result.")
        };
        var result = await query.TagWith("LearningLessons/Evidence").SingleOrDefaultAsync(ct);
        return result is null ? null : LearningLessonPracticeEvidence.FromCompletedProjection(item.Kind, result.Id, result.ProfileId,
            result.SourceId, result.Version, result.CreatedAt, result.EndedAt, result.Completed, result.Expected, result.Actual, result.Answered, result.SourceVersion);
    }
}
