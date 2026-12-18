namespace Application.Reading.Models;

public sealed record ReadingPracticeResultDto(string PassageId, long PassageVersion, string RequestedLocale,
    IReadOnlyList<ReadingAnswerResultDto> Items)
{
    public int QuestionCount => Items.Count;
    public int CorrectCount => Items.Count(item => item.IsCorrect);
    public int IncorrectCount => QuestionCount - CorrectCount;
    public decimal AccuracyPercentage => Math.Round(100m * CorrectCount / QuestionCount, 2);
}
