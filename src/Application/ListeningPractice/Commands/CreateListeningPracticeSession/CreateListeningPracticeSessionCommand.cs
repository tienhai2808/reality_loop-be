namespace Application.ListeningPractice.Commands.CreateListeningPracticeSession;

public sealed record CreateListeningPracticeSessionCommand(long ProfileId, Guid RequestId, string TopicCode, int QuestionCount = 10);
