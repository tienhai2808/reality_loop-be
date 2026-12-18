namespace Application.LearningTopicPractice.Commands.AnswerLearningTopicPracticeQuestion;

public sealed record AnswerLearningTopicPracticeQuestionCommand(long ProfileId, long SessionId, long SessionItemId,
    int SelectedOptionIndex, long Version);
