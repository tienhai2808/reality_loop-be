using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Domain.Reading;

namespace Infrastructure.Persistence.Seeding.Reading;

internal static class ReadingSeedData
{
    private static readonly DateTimeOffset PublishedAt = new(2026, 12, 18, 0, 0, 0, TimeSpan.Zero);
    // Generator 1023, milliseconds +22/+23 after the original Japanese seed allocation.
    // Per language: passages 1..20, passage locales 100..139,
    // questions 400..599, question locales 1000..1399. Keys stay stable across edits/reordering.
    private static readonly IReadOnlyDictionary<string, long> Allocations = new Dictionary<string, long>(StringComparer.Ordinal)
    {
        ["ja"] = 1_563_703_640_160_464_896L,
        ["de"] = 1_563_703_640_164_659_200L
    };
    private static readonly string[] Locales = ["vi", "en"];

    public static readonly ReadingPassage[] Passages;
    public static readonly ReadingPassageTranslation[] PassageTranslations;
    public static readonly ReadingQuestion[] Questions;
    public static readonly ReadingQuestionTranslation[] QuestionTranslations;

    static ReadingSeedData()
    {
        using var resource = typeof(ReadingSeedData).Assembly.GetManifestResourceStream("Reading.passages.json")
            ?? throw new InvalidOperationException("Embedded reading seed is missing.");
        var definitions = JsonSerializer.Deserialize<ReadingSeedPassage[]>(resource, new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
        }) ?? throw new InvalidOperationException("Embedded reading seed must contain a passage array.");
        if (definitions.Select(row => (row.LanguageCode, row.Key)).Distinct().Count() != definitions.Length ||
            definitions.Select(row => (row.LanguageCode, row.Code)).Distinct().Count() != definitions.Length)
            throw new InvalidOperationException("Reading seed passage keys and codes must be unique within each language.");
        var languages = CatalogSeedData.LanguageRows.ToDictionary(row => row.Code, row => row.Id, StringComparer.Ordinal);
        var passages = new List<ReadingPassage>();
        var passageTranslations = new List<ReadingPassageTranslation>();
        var questions = new List<ReadingQuestion>();
        var questionTranslations = new List<ReadingQuestionTranslation>();
        foreach (var definition in definitions.OrderBy(row => row.LanguageCode, StringComparer.Ordinal).ThenBy(row => row.Key))
        {
            if (!Allocations.TryGetValue(definition.LanguageCode, out var allocation) || definition.Key is < 1 or > 20)
                throw new InvalidOperationException("Reading seed passage is outside its reserved Snowflake allocation.");
            if (!definition.Translations.Keys.Order(StringComparer.Ordinal).SequenceEqual(new[] { "en", "vi" }) ||
                definition.Questions.Length == 0 || definition.Questions.Any(row => row.Key is < 1 or > 10) ||
                definition.Questions.Select(row => row.Key).Distinct().Count() != definition.Questions.Length ||
                definition.Questions.Select(row => row.Code).Distinct(StringComparer.Ordinal).Count() != definition.Questions.Length)
                throw new InvalidOperationException("Reading seed needs vi/en passage translations and distinct question keys/codes.");
            var passage = ReadingPassage.Create(allocation + definition.Key, languages[definition.LanguageCode], definition.Code,
                definition.Title, definition.Body, true, definition.Key - 1, PublishedAt);
            passages.Add(passage);
            for (var index = 0; index < Locales.Length; index++)
            {
                var locale = Locales[index];
                var localized = definition.Translations[locale];
                passageTranslations.Add(ReadingPassageTranslation.Create(allocation + 100 + (definition.Key - 1) * 2 + index,
                    passage, locale, localized.Title, localized.Body, localized.Notes, PublishedAt));
            }
            foreach (var source in definition.Questions.OrderBy(row => row.Key))
            {
                if (string.IsNullOrWhiteSpace(source.Evidence) || !passage.Body.Contains(source.Evidence.Normalize(NormalizationForm.FormC), StringComparison.Ordinal) ||
                    !source.Translations.Keys.Order(StringComparer.Ordinal).SequenceEqual(new[] { "en", "vi" }))
                    throw new InvalidOperationException($"Reading question {definition.LanguageCode}/{definition.Code}/{source.Code} needs passage evidence and vi/en translations.");
                var question = ReadingQuestion.Create(allocation + 400 + (definition.Key - 1) * 10 + source.Key - 1, passage,
                    source.Code, source.Prompt, source.Options, source.CorrectOptionIndex, true, source.Key - 1, PublishedAt);
                questions.Add(question);
                for (var index = 0; index < Locales.Length; index++)
                {
                    var locale = Locales[index];
                    var localized = source.Translations[locale];
                    questionTranslations.Add(ReadingQuestionTranslation.Create(allocation + 1000 + (definition.Key - 1) * 20 + (source.Key - 1) * 2 + index,
                        question, locale, localized.Prompt, localized.Options, localized.Explanation, PublishedAt));
                }
            }
        }
        Passages = passages.ToArray();
        PassageTranslations = passageTranslations.ToArray();
        Questions = questions.ToArray();
        QuestionTranslations = questionTranslations.ToArray();
    }
}
