namespace Application.LearningProgress.Models;

public sealed record GrammarProgressSummaryDto(string LearningProfileId, string TargetLanguage, int TotalPoints,
    int NotStartedPoints, int LearningPoints, int CompletedPoints, DateTimeOffset? LastStudiedAt)
{
    public decimal CompletionPercentage => TotalPoints == 0 ? 0 : Math.Round(100m * CompletedPoints / TotalPoints, 2);
}
