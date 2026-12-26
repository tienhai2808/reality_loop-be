namespace Application.ReadingPractice.Commands.CreateReadingPracticeSession;

public sealed record CreateReadingPracticeSessionCommand(long ProfileId, Guid RequestId, string PassageCode, long PassageVersion, int QuestionCount = 5);
