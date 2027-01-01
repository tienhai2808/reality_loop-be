namespace Application.LearningLessons.Commands.AbandonLearningLessonSession;

public sealed record AbandonLearningLessonSessionCommand(long ProfileId, long SessionId, long Version);
