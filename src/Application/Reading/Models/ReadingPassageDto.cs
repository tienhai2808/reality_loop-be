namespace Application.Reading.Models;

public sealed record ReadingPassageDto(ReadingPassageSummaryDto Passage, string Body, string? TranslatedBody,
    string? Notes, long? TranslationVersion);
