using Application.LearningTopics.Models;

namespace Application.LearningTopics.Commands.CheckLearningTopicPractice;

public sealed record CheckLearningTopicPracticeCommand(string LanguageCode, string TopicCode,
    IReadOnlyList<LearningTopicAnswerInput> Answers);
