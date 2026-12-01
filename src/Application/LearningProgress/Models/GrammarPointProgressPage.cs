namespace Application.LearningProgress.Models;

public sealed record GrammarPointProgressPage(IReadOnlyList<GrammarPointProgressDto> Items, string? NextCursor);
