using System.Globalization;
using Domain.LearningTopics;
using Domain.Pronunciation;
using Domain.Vocabulary;

namespace Infrastructure.Persistence.Seeding.LearningTopics;

internal static class LearningTopicSeedData
{
    internal static readonly DateTimeOffset PublishedAt = new(2026, 12, 2, 0, 0, 0, TimeSpan.Zero);
    // Reserved generator 1023 at milliseconds +6/+7. Existing allocations remain stable.
    private static readonly (string Code, long LanguageId, long Base, NumberSeedDefinition[] Numbers)[] Bundles =
    [
        ("ja", Japanese.FoundationSeedData.JapaneseId, Japanese.NumberSeedData.SeedBase, Japanese.NumberSeedData.Rows),
        ("de", German.FoundationSeedData.GermanId, German.NumberSeedData.SeedBase, German.NumberSeedData.Rows)
    ];
    private static readonly VocabularyEntry[] ExistingEntries = [.. Japanese.VocabularySeedData.EntryRows, .. German.VocabularySeedData.EntryRows];
    public static readonly VocabularyEntry[] AdditionalEntries = Bundles.SelectMany(bundle => bundle.Numbers
        .Where(number => !ExistingEntries.Any(entry => entry.LanguageId == bundle.LanguageId && entry.Term == number.Term))
        .Select(number => VocabularyEntry.Create(bundle.Base + 1000 + number.Key, bundle.LanguageId,
            "number-" + number.Value.ToString(CultureInfo.InvariantCulture), number.Term, number.Reading, null,
            true, 200 + number.Key, PublishedAt))).ToArray();
    public static readonly VocabularySense[] AdditionalSenses = AdditionalEntries.Select(entry =>
        VocabularySense.Create(entry.Id + 200, entry.Id, "number", PartOfSpeech.Numeral, 0, PublishedAt)).ToArray();
    public static readonly VocabularySenseTranslation[] AdditionalSenseTranslations = AdditionalSenses.SelectMany(sense => new[]
    {
        VocabularySenseTranslation.Create(sense.Id + 200, sense.Id, "vi",
            "Số " + AdditionalEntries.Single(entry => entry.Id == sense.VocabularyEntryId).Code[7..] + ".", null, PublishedAt),
        VocabularySenseTranslation.Create(sense.Id + 400, sense.Id, "en",
            "The number " + AdditionalEntries.Single(entry => entry.Id == sense.VocabularyEntryId).Code[7..] + ".", null, PublishedAt)
    }).ToArray();
    public static readonly LearningTopic[] TopicRows = Bundles.Select(bundle => LearningTopic.Create(bundle.Base,
        bundle.LanguageId, "numbers", bundle.Code == "ja" ? "数字の読み方" : "Zahlen lesen", true, 0, PublishedAt)).ToArray();
    public static readonly LearningTopicTranslation[] TranslationRows = TopicRows.SelectMany(topic => new[]
    {
        LearningTopicTranslation.Create(topic.Id + 1, topic.Id, "vi", "Số đếm",
            "Học số cơ bản, ghép hàng chục, trăm, nghìn và các số lớn. Đọc quy tắc, đối chiếu bảng tra rồi chọn cách đọc trong bài luyện. Bảng gồm các số nền tảng và ví dụ đại diện cho cách ghép số.", PublishedAt),
        LearningTopicTranslation.Create(topic.Id + 2, topic.Id, "en", "Numbers",
            "Learn basic numbers, tens, hundreds, thousands and larger values. Read the rules, use the reference table and choose a reading in short practice. The table provides building blocks and representative examples of number formation.", PublishedAt)
    }).ToArray();
    public static readonly LearningTopicItem[] ItemRows = BuildItems();
    public static readonly PronunciationRule[] AdditionalRules = Bundles.SelectMany(bundle => NumberRuleSeedData.Rows
        .Where(rule => rule.Language == bundle.Code).Select((rule, index) => PronunciationRule.Create(bundle.Base + 2000 + index,
            bundle.LanguageId, rule.Code, rule.NativeName, true, 12 + index, PublishedAt))).ToArray();
    public static readonly PronunciationRuleTranslation[] AdditionalRuleTranslations = Bundles.SelectMany(bundle => NumberRuleSeedData.Rows
        .Where(rule => rule.Language == bundle.Code).SelectMany((rule, index) => new[]
        {
            PronunciationRuleTranslation.Create(bundle.Base + 2100 + index * 2, bundle.Base + 2000 + index,
                "vi", rule.VietnameseName, rule.VietnameseExplanation, rule.VietnameseNote, PublishedAt),
            PronunciationRuleTranslation.Create(bundle.Base + 2101 + index * 2, bundle.Base + 2000 + index,
                "en", rule.EnglishName, rule.EnglishExplanation, rule.EnglishNote, PublishedAt)
        })).ToArray();
    public static readonly LearningTopicRule[] RuleLinkRows = TopicRows.SelectMany(topic => AdditionalRules.Where(rule => rule.LanguageId == topic.LanguageId)
        .OrderBy(rule => rule.SortOrder).Select((rule, index) => LearningTopicRule.Create(topic.Id + 300 + index, topic, rule, index, PublishedAt))).ToArray();

    private static LearningTopicItem[] BuildItems()
    {
        var entries = ExistingEntries.Concat(AdditionalEntries).ToDictionary(entry => (entry.LanguageId, entry.Term));
        return Bundles.SelectMany(bundle => bundle.Numbers.Select(number => LearningTopicItem.Create(bundle.Base + 100 + number.Key,
            TopicRows.Single(topic => topic.LanguageId == bundle.LanguageId), entries[(bundle.LanguageId, number.Term)],
            number.Value.ToString(CultureInfo.InvariantCulture), number.Alternatives, number.Key, PublishedAt))).ToArray();
    }
}
