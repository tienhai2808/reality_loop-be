namespace Application.Reading.Queries.GetReadingPassage;

public sealed record GetReadingPassageQuery(string LanguageCode, string PassageCode, string? Locale = null);
