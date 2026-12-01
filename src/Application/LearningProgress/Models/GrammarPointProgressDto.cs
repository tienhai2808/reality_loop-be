using Domain.LearningProgress;

namespace Application.LearningProgress.Models;

public sealed record GrammarPointProgressDto(string LearningProfileId, string GrammarPointId, string PointCode,
    int SortOrder, GrammarPointLearningState Status, long Version, DateTimeOffset? LastStudiedAt,
    DateTimeOffset? CompletedAt, DateTimeOffset? CreatedAt, DateTimeOffset? UpdatedAt)
{
    public static GrammarPointProgressDto From(GrammarPointProgress progress, string pointCode, int sortOrder) => new(
        progress.LearningProfileId.ToString(), progress.GrammarPointId.ToString(), pointCode, sortOrder,
        progress.Status == GrammarPointProgressStatus.Completed ? GrammarPointLearningState.Completed : GrammarPointLearningState.Learning,
        progress.Version, progress.LastStudiedAt, progress.CompletedAt, progress.CreatedAt, progress.UpdatedAt);
}
