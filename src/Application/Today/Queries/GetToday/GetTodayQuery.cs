namespace Application.Today.Queries.GetToday;

public sealed record GetTodayQuery(long ProfileId, int ContinueLimit = 5);
