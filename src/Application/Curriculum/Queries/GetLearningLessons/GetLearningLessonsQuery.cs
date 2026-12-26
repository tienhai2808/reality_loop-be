namespace Application.Curriculum.Queries.GetLearningLessons;

public sealed record GetLearningLessonsQuery(string LanguageCode, string CourseCode, string UnitCode, string? Locale = null, int PageSize = 20, string? After = null);
