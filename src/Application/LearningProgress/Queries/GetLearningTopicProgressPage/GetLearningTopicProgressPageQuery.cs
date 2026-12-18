namespace Application.LearningProgress.Queries.GetLearningTopicProgressPage;

public sealed record GetLearningTopicProgressPageQuery(long ProfileId, int PageSize = 20, string? After = null);
