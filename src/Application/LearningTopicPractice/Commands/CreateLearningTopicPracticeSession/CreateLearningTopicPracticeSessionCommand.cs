namespace Application.LearningTopicPractice.Commands.CreateLearningTopicPracticeSession;

public sealed record CreateLearningTopicPracticeSessionCommand(long ProfileId, Guid RequestId, string TopicCode, int QuestionCount = 10);
