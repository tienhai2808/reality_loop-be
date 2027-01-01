using Domain.Curriculum;

namespace Infrastructure.Persistence.Seeding.Curriculum;

internal sealed record CurriculumSeedCourse
{
    public required string LanguageCode { get; init; }
    public required string Code { get; init; }
    public required CurriculumSeedText Title { get; init; }
    public required CurriculumSeedText Description { get; init; }
    public required CurriculumSeedUnit[] Units { get; init; }
}

internal sealed record CurriculumSeedUnit
{
    public required int Key { get; init; }
    public required string Code { get; init; }
    public required CurriculumSeedText Title { get; init; }
    public required CurriculumSeedText Description { get; init; }
    public required CurriculumSeedLesson[] Lessons { get; init; }
}

internal sealed record CurriculumSeedLesson
{
    // Unique within the course, independent of the unit containing the lesson.
    public required int Key { get; init; }
    public required string Code { get; init; }
    public required CurriculumSeedText Title { get; init; }
    public required CurriculumSeedText Objective { get; init; }
    public required CurriculumSeedActivity[] Activities { get; init; }
}

internal sealed record CurriculumSeedActivity
{
    public required int Key { get; init; }
    public required string Code { get; init; }
    public required LearningActivityKind Kind { get; init; }
    public required string SourceCode { get; init; }
    // Character code for handwriting; sense code for vocabulary.
    public string? RelatedCode { get; init; }
}

internal sealed record CurriculumSeedText
{
    public required string Native { get; init; }
    public required string Vi { get; init; }
    public required string En { get; init; }
}
