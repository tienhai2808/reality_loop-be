namespace Application.LearningTopics.Models;

public sealed record LearningTopicPracticeResultDto(IReadOnlyList<LearningTopicAnswerDto> Items)
{
    public int QuestionCount => Items.Count;
    public int CorrectCount => Items.Count(item => item.IsCorrect);
    public decimal AccuracyPercentage => Math.Round(CorrectCount * 100m / QuestionCount, 2);
}
