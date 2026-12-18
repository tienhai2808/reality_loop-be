namespace Application.LearningProgress.Models;

public sealed record ListeningTopicProgressSummaryDto(string LearningProfileId, string TargetLanguage, int TotalTopicCount,
    int PracticedTopicCount, long CompletedSessionCount, long AnsweredQuestionCount, long CorrectAnswerCount, DateTimeOffset? LastPracticedAt)
{
    public long IncorrectAnswerCount => AnsweredQuestionCount - CorrectAnswerCount;
    public decimal? AccuracyPercentage => AnsweredQuestionCount == 0 ? null : Math.Round(CorrectAnswerCount * 100m / AnsweredQuestionCount, 2);
}
