namespace Application.Curriculum.Queries.GetLearningLessonActivities;

public sealed record GetLearningLessonActivitiesQuery(string LanguageCode, string CourseCode, string UnitCode, string LessonCode, string? Locale = null, int PageSize = 20, string? After = null);
