namespace Application.LearningLessons.Queries.GetNextLearningLesson;

public sealed record GetNextLearningLessonQuery(long ProfileId, long? CourseId);
