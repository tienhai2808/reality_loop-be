namespace Application.ListeningPractice.Commands.AbandonListeningPracticeSession;

public sealed record AbandonListeningPracticeSessionCommand(long ProfileId, long SessionId, long Version);
