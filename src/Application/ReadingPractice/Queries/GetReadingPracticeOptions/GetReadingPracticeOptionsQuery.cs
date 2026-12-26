namespace Application.ReadingPractice.Queries.GetReadingPracticeOptions;

public sealed record GetReadingPracticeOptionsQuery(long ProfileId, int PageSize = 20, string? After = null);
