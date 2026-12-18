namespace Application.Reading.Queries.GetReadingPassages;

public sealed record GetReadingPassagesQuery(string LanguageCode, string? Locale = null, int PageSize = 20, string? After = null);
