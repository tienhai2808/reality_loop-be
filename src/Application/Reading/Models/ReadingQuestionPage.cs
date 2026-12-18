namespace Application.Reading.Models;

public sealed record ReadingQuestionPage(string PassageId, long PassageVersion, string RequestedLocale,
    IReadOnlyList<ReadingQuestionDto> Items, string? NextCursor);
