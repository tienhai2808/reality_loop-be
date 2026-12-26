namespace Application.ReadingPractice.Commands.AnswerReadingPracticeQuestion;

public sealed record AnswerReadingPracticeQuestionCommand(long ProfileId, long SessionId, long SessionItemId,
    int SelectedOptionIndex, long Version);
