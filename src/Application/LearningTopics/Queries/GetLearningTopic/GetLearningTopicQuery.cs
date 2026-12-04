namespace Application.LearningTopics.Queries.GetLearningTopic;

public sealed record GetLearningTopicQuery(string LanguageCode, string TopicCode, string? Locale = null);
