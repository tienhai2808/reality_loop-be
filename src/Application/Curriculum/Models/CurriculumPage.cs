namespace Application.Curriculum.Models;

public sealed record CurriculumPage<T>(IReadOnlyList<T> Items, string? NextCursor);
