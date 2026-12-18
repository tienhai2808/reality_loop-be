namespace Application.Reading.Models;

public sealed record ReadingPassagePage(IReadOnlyList<ReadingPassageSummaryDto> Items, string? NextCursor);
