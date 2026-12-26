namespace Application.ReadingPractice.Commands.AbandonReadingPracticeSession;

public sealed record AbandonReadingPracticeSessionCommand(long ProfileId, long SessionId, long Version);
