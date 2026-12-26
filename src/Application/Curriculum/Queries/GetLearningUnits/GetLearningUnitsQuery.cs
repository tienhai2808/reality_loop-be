namespace Application.Curriculum.Queries.GetLearningUnits;

public sealed record GetLearningUnitsQuery(string LanguageCode, string CourseCode, string? Locale = null, int PageSize = 20, string? After = null);
