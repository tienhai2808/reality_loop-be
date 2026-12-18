using Domain.LearningTopicPractice;

namespace Application.LearningTopicPractice.Models;

public sealed record LearningTopicPracticeSessionSummaryDto(string Id, Guid RequestId, string LearningProfileId,
    string LearningTopicId, string LanguageId, string TargetLanguage, string ExplanationLanguage, long TopicVersion,
    int QuestionCount, LearningTopicPracticeSessionStatus Status, int AnsweredCount, int CorrectCount, long Version,
    DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt, DateTimeOffset? EndedAt, DateTimeOffset? ProgressRecordedAt)
{
    public int IncorrectCount => AnsweredCount - CorrectCount;
    public int UnansweredCount => QuestionCount - AnsweredCount;
    public decimal? AccuracyPercentage => AnsweredCount == 0 ? null : Math.Round(CorrectCount * 100m / AnsweredCount, 2);

    public static LearningTopicPracticeSessionSummaryDto From(LearningTopicPracticeSession session) => new(
        session.Id.ToString(), session.RequestId, session.LearningProfileId.ToString(), session.LearningTopicId.ToString(),
        session.LanguageId.ToString(), session.TargetLanguage, session.ExplanationLanguage, session.TopicVersion,
        session.QuestionCount, session.Status, session.AnsweredCount, session.CorrectCount, session.Version,
        session.CreatedAt, session.UpdatedAt, session.EndedAt, session.ProgressRecordedAt);
}
