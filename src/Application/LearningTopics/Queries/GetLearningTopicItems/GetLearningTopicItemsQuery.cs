namespace Application.LearningTopics.Queries.GetLearningTopicItems;

public sealed record GetLearningTopicItemsQuery(string LanguageCode, string TopicCode, int PageSize = 50, string? After = null);
