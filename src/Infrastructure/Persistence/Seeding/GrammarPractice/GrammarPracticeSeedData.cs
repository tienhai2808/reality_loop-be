using Domain.GrammarPractice;

namespace Infrastructure.Persistence.Seeding.GrammarPractice;

internal static class GrammarPracticeSeedData
{
    private static readonly DateTimeOffset PublishedAt = new(2026, 11, 11, 0, 0, 0, TimeSpan.Zero);
    // Reserved generator 1023, milliseconds +3/+4 after the original Japanese allocation.
    private const long JapaneseBase = 1_563_703_640_080_773_120L;
    private const long GermanBase = 1_563_703_640_084_967_424L;
    // Generator 1023, millisecond +5, exercise offsets 0..99 and translation offsets 200..399.
    private const long JapaneseExpansionBase = 1_563_703_640_089_161_728L;
    private static readonly (string Language, long Base, DateTimeOffset PublishedAt, GrammarExerciseSeedDefinition[] Rows)[] Bundles =
    [
        ("ja", JapaneseBase, PublishedAt, Japanese.GrammarExerciseSeedData.Rows),
        ("de", GermanBase, PublishedAt, German.GrammarExerciseSeedData.Rows),
        ("ja", JapaneseExpansionBase, new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero),
            Japanese.GrammarExerciseExpansionSeedData.Rows)
    ];

    // Generator 1023 at milliseconds +12/+13. Existing bundles and translation offsets are unchanged.
    private static readonly DateTimeOffset CompletedAt = new(2026, 12, 3, 0, 0, 0, TimeSpan.Zero);
    private static readonly (string Language, long Base, GrammarExerciseSeedDefinition[] Rows)[] CompletionBundles =
    [
        ("ja", 1563703640118521856L, Japanese.GrammarExerciseCompletionSeedData.Rows),
        ("de", 1563703640122716160L, German.GrammarExerciseCompletionSeedData.Rows)
    ];

    public static readonly GrammarExercise[] ExerciseRows = [.. BuildExercises(), .. BuildCompletionExercises()];
    public static readonly GrammarExerciseTranslation[] TranslationRows = [.. BuildTranslations(), .. BuildCompletionTranslations()];

    private static GrammarExercise[] BuildCompletionExercises()
    {
        var languages = CatalogSeedData.LanguageRows.ToDictionary(row => row.Code, row => row.Id);
        var points = CatalogSeedData.GrammarPointRows.ToDictionary(row => (row.LanguageId, row.Code));
        return CompletionBundles.SelectMany(bundle => bundle.Rows.Select(row => GrammarExercise.Create(bundle.Base + row.Key,
            points[(languages[bundle.Language], row.GrammarPointCode)].Id, $"complete-{row.Key}", row.Prompt,
            row.Options, row.CorrectOptionIndex, true, row.Key % 10, CompletedAt))).ToArray();
    }

    private static GrammarExerciseTranslation[] BuildCompletionTranslations() => CompletionBundles.SelectMany(bundle => bundle.Rows.SelectMany(row => new[]
    {
        GrammarExerciseTranslation.Create(bundle.Base + 1000 + row.Key * 2, bundle.Base + row.Key, "vi", row.VietnameseInstruction,
            $"{row.VietnameseExplanation} Câu hoàn chỉnh là {row.Prompt.Replace("{blank}", row.Options[row.CorrectOptionIndex], StringComparison.Ordinal)}", CompletedAt),
        GrammarExerciseTranslation.Create(bundle.Base + 1001 + row.Key * 2, bundle.Base + row.Key, "en", row.EnglishInstruction,
            $"{row.EnglishExplanation} The completed sentence is {row.Prompt.Replace("{blank}", row.Options[row.CorrectOptionIndex], StringComparison.Ordinal)}", CompletedAt)
    })).ToArray();

    private static GrammarExercise[] BuildExercises()
    {
        var languages = CatalogSeedData.LanguageRows.ToDictionary(row => row.Code, row => row.Id);
        var points = CatalogSeedData.GrammarPointRows.ToDictionary(row => (row.LanguageId, row.Code));
        return Bundles.SelectMany(bundle => bundle.Rows.Select(row => GrammarExercise.Create(bundle.Base + row.Key,
            points[(languages[bundle.Language], row.GrammarPointCode)].Id, $"fill-{row.Key}", row.Prompt,
            row.Options, row.CorrectOptionIndex, true, row.Key, bundle.PublishedAt))).ToArray();
    }

    private static GrammarExerciseTranslation[] BuildTranslations() => Bundles.SelectMany(bundle => bundle.Rows.SelectMany(row => new[]
    {
        GrammarExerciseTranslation.Create(bundle.Base + 200 + row.Key * 2, bundle.Base + row.Key, "vi",
            row.VietnameseInstruction, $"{row.VietnameseExplanation} Câu hoàn chỉnh là {row.Prompt.Replace("{blank}", row.Options[row.CorrectOptionIndex], StringComparison.Ordinal)}", bundle.PublishedAt),
        GrammarExerciseTranslation.Create(bundle.Base + 201 + row.Key * 2, bundle.Base + row.Key, "en",
            row.EnglishInstruction, $"{row.EnglishExplanation} The completed sentence is {row.Prompt.Replace("{blank}", row.Options[row.CorrectOptionIndex], StringComparison.Ordinal)}", bundle.PublishedAt)
    })).ToArray();
}
