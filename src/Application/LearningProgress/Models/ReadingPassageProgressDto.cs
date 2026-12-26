namespace Application.LearningProgress.Models;

public sealed record ReadingPassageProgressDto(string LearningProfileId, string ReadingPassageId, string PassageCode,
    int SortOrder, bool IsAvailable, int AvailableQuestionCount, long CompletedSessionCount, long AnsweredQuestionCount, long CorrectAnswerCount,
    DateTimeOffset? LastPracticedAt, long Version, DateTimeOffset? CreatedAt, DateTimeOffset? UpdatedAt)
{
    public long IncorrectAnswerCount => AnsweredQuestionCount - CorrectAnswerCount;
    public decimal? AccuracyPercentage => AnsweredQuestionCount == 0 ? null : Math.Round(CorrectAnswerCount * 100m / AnsweredQuestionCount, 2);
}

