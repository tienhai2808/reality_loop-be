namespace Application.LearningLessons.Queries.GetLearningLessonProgressSummary;

public sealed record GetLearningLessonProgressSummaryQuery(long ProfileId, long? CourseId, long? UnitId = null);
