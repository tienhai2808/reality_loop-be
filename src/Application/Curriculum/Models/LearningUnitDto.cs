namespace Application.Curriculum.Models;

public sealed record LearningUnitDto(LearningUnitSummaryDto Unit, string NativeDescription, string Description);
