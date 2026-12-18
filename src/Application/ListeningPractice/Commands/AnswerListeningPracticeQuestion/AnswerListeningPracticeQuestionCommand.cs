namespace Application.ListeningPractice.Commands.AnswerListeningPracticeQuestion;

public sealed record AnswerListeningPracticeQuestionCommand(long ProfileId, long SessionId, long SessionItemId,
    int SelectedOptionIndex, long Version);
