using System.ComponentModel.DataAnnotations;

namespace Api.Contracts.LearningLessons;

public sealed record GetLearningLessonProgressRequest
{
    [Range(1, long.MaxValue)] public long? CourseId { get; init; }
    [Range(1, long.MaxValue)] public long? UnitId { get; init; }
    [Range(1, 100)] public int PageSize { get; init; } = 20;
    [StringLength(19, MinimumLength = 1)] public string? After { get; init; }
}

public sealed record GetLearningLessonCourseScopeRequest
{
    [Range(1, long.MaxValue)] public long? CourseId { get; init; }
}

public sealed record GetLearningLessonSummaryRequest
{
    [Range(1, long.MaxValue)] public long? CourseId { get; init; }
    [Range(1, long.MaxValue)] public long? UnitId { get; init; }
}
