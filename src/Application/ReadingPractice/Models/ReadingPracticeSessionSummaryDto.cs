using Domain.ReadingPractice;

namespace Application.ReadingPractice.Models;

public sealed record ReadingPracticeSessionSummaryDto(string Id, Guid RequestId, string LearningProfileId,
    string ReadingPassageId, string PassageCode, string NativeTitle, string Title, string LanguageId,
    string TargetLanguage, string ExplanationLanguage, long PassageVersion, int QuestionCount,
    ReadingPracticeSessionStatus Status, int AnsweredCount, int CorrectCount, long Version,
    DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt, DateTimeOffset? EndedAt, DateTimeOffset? ProgressRecordedAt)
{
    public int IncorrectCount => AnsweredCount - CorrectCount;
    public int UnansweredCount => QuestionCount - AnsweredCount;
    public decimal? AccuracyPercentage => AnsweredCount == 0 ? null : Math.Round(CorrectCount * 100m / AnsweredCount, 2);

    public static ReadingPracticeSessionSummaryDto From(ReadingPracticeSession session) => new(
        session.Id.ToString(), session.RequestId, session.LearningProfileId.ToString(), session.ReadingPassageId.ToString(),
        session.PassageCode, session.NativeTitle, session.Title, session.LanguageId.ToString(), session.TargetLanguage,
        session.ExplanationLanguage, session.PassageVersion, session.QuestionCount, session.Status, session.AnsweredCount,
        session.CorrectCount, session.Version, session.CreatedAt, session.UpdatedAt, session.EndedAt, session.ProgressRecordedAt);
}
