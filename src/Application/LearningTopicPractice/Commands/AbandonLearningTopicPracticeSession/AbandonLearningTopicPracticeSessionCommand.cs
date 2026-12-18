namespace Application.LearningTopicPractice.Commands.AbandonLearningTopicPracticeSession;

public sealed record AbandonLearningTopicPracticeSessionCommand(long ProfileId, long SessionId, long Version);
