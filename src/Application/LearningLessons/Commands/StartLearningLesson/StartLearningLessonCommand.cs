namespace Application.LearningLessons.Commands.StartLearningLesson;

public sealed record StartLearningLessonCommand(long ProfileId, long LessonId, long LessonVersion, Guid RequestId);
