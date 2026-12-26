namespace Application.Curriculum.Queries.GetLearningUnit;

public sealed record GetLearningUnitQuery(string LanguageCode, string CourseCode, string UnitCode, string? Locale = null);
