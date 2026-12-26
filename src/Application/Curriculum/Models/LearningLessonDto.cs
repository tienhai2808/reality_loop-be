namespace Application.Curriculum.Models;

public sealed record LearningLessonDto(LearningLessonSummaryDto Lesson, string NativeObjective, string Objective);
