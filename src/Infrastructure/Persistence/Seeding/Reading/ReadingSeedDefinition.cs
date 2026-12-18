namespace Infrastructure.Persistence.Seeding.Reading;

internal sealed record ReadingSeedPassage
{
    public required int Key { get; init; }
    public required string LanguageCode { get; init; }
    public required string Code { get; init; }
    public required string Title { get; init; }
    public required string Body { get; init; }
    public required Dictionary<string, ReadingSeedPassageTranslation> Translations { get; init; }
    public required ReadingSeedQuestion[] Questions { get; init; }
}

internal sealed record ReadingSeedPassageTranslation
{
    public required string Title { get; init; }
    public required string Body { get; init; }
    public string? Notes { get; init; }
}

internal sealed record ReadingSeedQuestion
{
    public required int Key { get; init; }
    public required string Code { get; init; }
    public required string Prompt { get; init; }
    public required string[] Options { get; init; }
    public required int CorrectOptionIndex { get; init; }
    public required string Evidence { get; init; }
    public required Dictionary<string, ReadingSeedQuestionTranslation> Translations { get; init; }
}

internal sealed record ReadingSeedQuestionTranslation
{
    public required string Prompt { get; init; }
    public required string[] Options { get; init; }
    public required string Explanation { get; init; }
}
