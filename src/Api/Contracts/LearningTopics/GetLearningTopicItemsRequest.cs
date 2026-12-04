using System.ComponentModel.DataAnnotations;

namespace Api.Contracts.LearningTopics;

public sealed record GetLearningTopicItemsRequest
{
    [Range(1, 100)] public int PageSize { get; init; } = 50;
    [StringLength(30, MinimumLength = 1)] public string? After { get; init; }
}
