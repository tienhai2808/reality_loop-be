namespace Application.LearningLessons.Queries.GetLearningLessonSessions;

public sealed record GetLearningLessonSessionsQuery(long ProfileId, long? LessonId, Domain.LearningLessons.LearningLessonSessionStatus? Status, int PageSize, string? Before);
