namespace Application.Curriculum.Queries.GetLearningCourse;

public sealed record GetLearningCourseQuery(string LanguageCode, string CourseCode, string? Locale = null);
