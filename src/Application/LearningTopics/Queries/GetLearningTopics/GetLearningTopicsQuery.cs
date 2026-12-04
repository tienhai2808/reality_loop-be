namespace Application.LearningTopics.Queries.GetLearningTopics;

public sealed record GetLearningTopicsQuery(string LanguageCode, string? Locale = null);
