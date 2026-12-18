namespace Application.LearningProgress.Queries.GetListeningTopicProgressPage;

public sealed record GetListeningTopicProgressPageQuery(long ProfileId, int PageSize = 20, string? After = null);
