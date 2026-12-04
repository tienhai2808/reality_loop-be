namespace Application.LearningTopics.Commands.CreateLearningTopicPractice;

public sealed record CreateLearningTopicPracticeCommand(string LanguageCode, string TopicCode, int QuestionCount = 5);
