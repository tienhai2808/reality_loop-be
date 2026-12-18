namespace Application.Today.Models;

public sealed record TodayCatalogProgressDto(int Total, int Learning, int Completed, DateTimeOffset? LastStudiedAt)
{
    public int NotStarted => Total - Learning - Completed;
    public decimal CompletionPercentage => Total == 0 ? 0 : Math.Round(100m * Completed / Total, 2);
}
