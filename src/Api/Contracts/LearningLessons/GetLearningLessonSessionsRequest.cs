using System.ComponentModel.DataAnnotations;
using Domain.LearningLessons;

namespace Api.Contracts.LearningLessons;

public sealed record GetLearningLessonSessionsRequest
{
    [Range(1, long.MaxValue)] public long? LessonId { get; init; }
    [EnumDataType(typeof(LearningLessonSessionStatus))] public LearningLessonSessionStatus? Status { get; init; }
    [Range(1, 100)] public int PageSize { get; init; } = 20;
    [StringLength(19, MinimumLength = 1)] public string? Before { get; init; }
}
