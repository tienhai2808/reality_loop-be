namespace Application.Reading.Queries.GetReadingQuestions;

public sealed record GetReadingQuestionsQuery(string LanguageCode, string PassageCode, long PassageVersion, string? Locale = null, int PageSize = 20, string? After = null);
