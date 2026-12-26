namespace Application.Curriculum.Queries.GetLearningLesson;

public sealed record GetLearningLessonQuery(string LanguageCode, string CourseCode, string UnitCode, string LessonCode, string? Locale = null);
