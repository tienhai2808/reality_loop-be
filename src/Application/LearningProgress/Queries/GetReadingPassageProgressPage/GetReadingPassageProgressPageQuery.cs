namespace Application.LearningProgress.Queries.GetReadingPassageProgressPage;

public sealed record GetReadingPassageProgressPageQuery(long ProfileId, int PageSize = 20, string? After = null);
