namespace Application.LearningTopics.Models;

public sealed record LearningTopicPracticeQuestionDto(string ItemId, string DisplayText, IReadOnlyList<string> Options,
    long Version, long VocabularyVersion);
