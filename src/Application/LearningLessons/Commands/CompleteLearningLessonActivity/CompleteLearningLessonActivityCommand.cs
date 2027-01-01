namespace Application.LearningLessons.Commands.CompleteLearningLessonActivity;

public sealed record CompleteLearningLessonActivityCommand(long ProfileId, long SessionId, long ItemId, long Version, long? ResultId, long? CharacterId);
