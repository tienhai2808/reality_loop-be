namespace Application.LearningTopics.Models;

public sealed record LearningTopicAnswerInput(string ItemId, string Answer, long Version, long VocabularyVersion);
