namespace Application.Curriculum.Models;

public sealed record LearningCourseDto(LearningCourseSummaryDto Course, string NativeDescription, string Description);
