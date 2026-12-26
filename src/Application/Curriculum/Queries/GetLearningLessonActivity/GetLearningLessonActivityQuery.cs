namespace Application.Curriculum.Queries.GetLearningLessonActivity;

public sealed record GetLearningLessonActivityQuery(string LanguageCode, string CourseCode, string UnitCode, string LessonCode, string ActivityCode, string? Locale = null);
