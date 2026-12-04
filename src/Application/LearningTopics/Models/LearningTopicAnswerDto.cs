namespace Application.LearningTopics.Models;

public sealed record LearningTopicAnswerDto(string ItemId, string DisplayText, string SubmittedAnswer, bool IsCorrect,
    string ExpectedAnswer, IReadOnlyList<string> AlternativeReadings, string Term);
