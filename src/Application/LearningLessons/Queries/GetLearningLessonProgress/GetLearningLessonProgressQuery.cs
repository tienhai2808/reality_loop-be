namespace Application.LearningLessons.Queries.GetLearningLessonProgress;

public sealed record GetLearningLessonProgressQuery(long ProfileId, long? CourseId, long? UnitId, int PageSize, string? After);
