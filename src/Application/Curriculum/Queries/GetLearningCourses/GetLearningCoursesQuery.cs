namespace Application.Curriculum.Queries.GetLearningCourses;

public sealed record GetLearningCoursesQuery(string LanguageCode, string? Locale = null, int PageSize = 20, string? After = null);
