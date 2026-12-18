using System.ComponentModel.DataAnnotations;
using Domain.LearningTopicPractice;

namespace Api.Contracts.LearningTopicPractice;

public sealed record GetLearningTopicPracticeSessionsRequest
{
    [StringLength(64, MinimumLength = 1)] public string? TopicCode { get; init; }
    [EnumDataType(typeof(LearningTopicPracticeSessionStatus))] public LearningTopicPracticeSessionStatus? Status { get; init; }
    [Range(1, 100)] public int PageSize { get; init; } = 20;
    [StringLength(19, MinimumLength = 1)] public string? Before { get; init; }
}
