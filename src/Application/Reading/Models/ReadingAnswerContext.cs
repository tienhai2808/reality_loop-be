namespace Application.Reading.Models;

public sealed record ReadingAnswerContext(long PassageId, long PassageVersion, IReadOnlyList<ReadingAnswerSource> Sources);
