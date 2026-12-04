using Domain.LearningTopics;
using Domain.Pronunciation;
using Domain.Vocabulary;

namespace Infrastructure.Persistence.Seeding.LearningTopics;

internal static class EverydayTopicSeedData
{
    internal static readonly DateTimeOffset PublishedAt = new(2026, 12, 3, 0, 0, 0, TimeSpan.Zero);
    private static readonly EverydayTopicDefinitions.Bundle[] Bundles = EverydayTopicDefinitions.Rows;
    private static readonly Dictionary<string, long> Languages = new()
    {
        ["ja"] = Japanese.FoundationSeedData.JapaneseId,
        ["de"] = German.FoundationSeedData.GermanId
    };
    private static readonly VocabularyEntry[] ExistingEntries =
    [.. Japanese.VocabularySeedData.EntryRows, .. German.VocabularySeedData.EntryRows,
        .. LearningTopicSeedData.AdditionalEntries, .. TimeAndCalendarSeedData.AdditionalEntries];

    // Match reading too: 十 as a counter is とお, while the cardinal is じゅう.
    private static readonly (EverydayTopicDefinitions.Bundle Bundle, TopicItemSeedDefinition Item)[] MissingEntries = Bundles
        .SelectMany(bundle => bundle.Items.Select(item => (Bundle: bundle, Item: item)))
        .Where(row => !ExistingEntries.Any(entry => entry.LanguageId == Languages[row.Bundle.Language] &&
            entry.Term == row.Item.Term && entry.Reading == row.Item.Reading))
        .DistinctBy(row => (Languages[row.Bundle.Language], row.Item.Term, row.Item.Reading)).ToArray();

    public static readonly VocabularyEntry[] AdditionalEntries = MissingEntries.Select(row => VocabularyEntry.Create(
        row.Bundle.SeedBase + 1000 + row.Item.Key, Languages[row.Bundle.Language], row.Bundle.Code + "-" + row.Item.Code,
        row.Item.Term, row.Item.Reading, null, true, 1000 + row.Bundle.SortOrder * 400 + row.Item.Key, PublishedAt)).ToArray();
    public static readonly VocabularySense[] AdditionalSenses = MissingEntries.Select(row => VocabularySense.Create(
        row.Bundle.SeedBase + 1400 + row.Item.Key, row.Bundle.SeedBase + 1000 + row.Item.Key,
        row.Item.Code, row.Item.PartOfSpeech, 0, PublishedAt)).ToArray();
    public static readonly VocabularySenseTranslation[] AdditionalSenseTranslations = MissingEntries.SelectMany(row => new[]
    {
        VocabularySenseTranslation.Create(row.Bundle.SeedBase + 1800 + row.Item.Key,
            row.Bundle.SeedBase + 1400 + row.Item.Key, "vi", row.Item.VietnameseMeaning, null, PublishedAt),
        VocabularySenseTranslation.Create(row.Bundle.SeedBase + 2200 + row.Item.Key,
            row.Bundle.SeedBase + 1400 + row.Item.Key, "en", row.Item.EnglishMeaning, null, PublishedAt)
    }).ToArray();
    public static readonly LearningTopic[] TopicRows = Bundles.Select(bundle => LearningTopic.Create(bundle.SeedBase,
        Languages[bundle.Language], bundle.Code, bundle.NativeName, true, bundle.SortOrder, PublishedAt)).ToArray();
    public static readonly LearningTopicTranslation[] TranslationRows = Bundles.SelectMany(bundle => new[]
    {
        LearningTopicTranslation.Create(bundle.SeedBase + 1, bundle.SeedBase, "vi", bundle.VietnameseName, bundle.VietnameseIntroduction, PublishedAt),
        LearningTopicTranslation.Create(bundle.SeedBase + 2, bundle.SeedBase, "en", bundle.EnglishName, bundle.EnglishIntroduction, PublishedAt)
    }).ToArray();
    public static readonly LearningTopicItem[] ItemRows = BuildItems();
    public static readonly PronunciationRule[] AdditionalRules = Bundles.SelectMany(bundle => bundle.Rules.Select(rule => PronunciationRule.Create(
        bundle.SeedBase + 3000 + rule.Key, Languages[bundle.Language], bundle.Code + "-" + rule.Code, rule.NativeName,
        true, 30 + (bundle.SortOrder - 3) * 6 + rule.Key, PublishedAt))).ToArray();
    public static readonly PronunciationRuleTranslation[] AdditionalRuleTranslations = Bundles.SelectMany(bundle => bundle.Rules.SelectMany(rule => new[]
    {
        PronunciationRuleTranslation.Create(bundle.SeedBase + 3100 + rule.Key * 2, bundle.SeedBase + 3000 + rule.Key,
            "vi", rule.VietnameseName, rule.VietnameseExplanation, null, PublishedAt),
        PronunciationRuleTranslation.Create(bundle.SeedBase + 3101 + rule.Key * 2, bundle.SeedBase + 3000 + rule.Key,
            "en", rule.EnglishName, rule.EnglishExplanation, null, PublishedAt)
    })).ToArray();
    public static readonly LearningTopicRule[] RuleLinkRows = Bundles.SelectMany(bundle => bundle.Rules.Select(rule => LearningTopicRule.Create(
        bundle.SeedBase + 500 + rule.Key, TopicRows.Single(topic => topic.Id == bundle.SeedBase),
        AdditionalRules.Single(source => source.Id == bundle.SeedBase + 3000 + rule.Key), rule.Key, PublishedAt))).ToArray();

    private static LearningTopicItem[] BuildItems()
    {
        var entries = ExistingEntries.Concat(AdditionalEntries).ToDictionary(entry => (entry.LanguageId, entry.Term, entry.Reading));
        return Bundles.SelectMany(bundle => bundle.Items.Select(item => LearningTopicItem.Create(bundle.SeedBase + 100 + item.Key,
            TopicRows.Single(topic => topic.Id == bundle.SeedBase), entries[(Languages[bundle.Language], item.Term, item.Reading)],
            item.DisplayText, item.Alternatives, item.Key, PublishedAt))).ToArray();
    }
}
