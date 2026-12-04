using Domain.LearningTopics;
using Domain.Pronunciation;
using Domain.Vocabulary;

namespace Infrastructure.Persistence.Seeding.LearningTopics;

internal static class TimeAndCalendarSeedData
{
    internal static readonly DateTimeOffset PublishedAt = new(2026, 12, 2, 0, 0, 0, TimeSpan.Zero);
    // Generator 1023, milliseconds +8..+11. Each allocation reserves a separate topic.
    private sealed record Bundle(string Language, long LanguageId, long SeedBase, string Code, string NativeName,
        string VietnameseName, string EnglishName, string VietnameseIntroduction, string EnglishIntroduction,
        int SortOrder, TopicItemSeedDefinition[] Items);

    private static readonly Bundle[] Bundles =
    [
        new("ja", Japanese.FoundationSeedData.JapaneseId, Japanese.CalendarSeedData.SeedBase, "calendar", "曜日と日付",
            "Thứ, ngày tháng và năm", "Days, dates and years",
            "Học đủ bảy thứ, mười hai tháng và ngày 1–31 trong tháng. Đối chiếu các cách đọc đặc biệt, cách đọc năm, ngày tương đối và mẫu hỏi ngày. Các năm và ngày đầy đủ là ví dụ đại diện.",
            "Learn all seven weekdays, twelve months and calendar days 1–31. Study irregular readings, years, relative dates and date questions. Years and complete dates are representative examples.",
            1, Japanese.CalendarSeedData.Rows),
        new("de", German.FoundationSeedData.GermanId, German.CalendarSeedData.SeedBase, "calendar", "Wochentage und Datum",
            "Thứ, ngày tháng và năm", "Days, dates and years",
            "Học đủ bảy thứ, mười hai tháng và cách đọc ngày 1–31 trong câu Heute ist der … . Tìm hiểu số thứ tự, am/im, năm và mẫu hỏi ngày. Các năm và ngày đầy đủ là ví dụ đại diện.",
            "Learn all seven weekdays, twelve months and calendar days 1–31 in the frame Heute ist der … . Study ordinal endings, am/im, years and date questions. Years and complete dates are representative examples.",
            1, German.CalendarSeedData.Rows),
        new("ja", Japanese.FoundationSeedData.JapaneseId, Japanese.ClockTimeSeedData.SeedBase, "clock-time", "時刻の読み方",
            "Giờ và phút", "Clock time",
            "Tra đủ giờ 0–23 và phút 0–59, học biến âm của 分, cách dùng 午前/午後 và 半. Luyện thêm giờ ghép và mẫu hỏi giờ. Phút được đọc riêng trong bảng để nhận biết quy tắc; khi phút bằng 0 thường chỉ đọc giờ.",
            "Look up every hour from 0–23 and minute from 0–59. Learn sound changes with 分, 午前/午後 and 半, then practise combined times and questions. Isolated minutes show the reading pattern; zero minutes are usually omitted in complete times.",
            2, Japanese.ClockTimeSeedData.Rows),
        new("de", German.FoundationSeedData.GermanId, German.ClockTimeSeedData.SeedBase, "clock-time", "Uhrzeiten",
            "Giờ và phút", "Clock time",
            "Tra đủ giờ 0–23 và phút 0–59, đọc giờ chính thức và cách nói thông dụng với nach, vor, halb. Bảng phút luyện số đứng sau Uhr nên phút 1 dùng eins; giờ 1 dùng ein Uhr. Các giờ ghép là ví dụ đại diện.",
            "Look up every hour from 0–23 and minute from 0–59. Learn official times and common forms with nach, vor and halb. The minute table gives the number after Uhr, so minute 1 uses eins; one o'clock uses ein Uhr. Combined times are representative examples.",
            2, German.ClockTimeSeedData.Rows)
    ];

    // Use the original catalogs directly to avoid a CatalogSeedData initialization cycle.
    private static readonly VocabularyEntry[] ExistingEntries =
    [.. Japanese.VocabularySeedData.EntryRows, .. German.VocabularySeedData.EntryRows, .. LearningTopicSeedData.AdditionalEntries];

    private static readonly (Bundle Bundle, TopicItemSeedDefinition Item)[] MissingEntries = Bundles
        .SelectMany(bundle => bundle.Items.Select(item => (Bundle: bundle, Item: item)))
        .Where(row => !ExistingEntries.Any(entry => entry.LanguageId == row.Bundle.LanguageId && entry.Term == row.Item.Term))
        .DistinctBy(row => (row.Bundle.LanguageId, row.Item.Term)).ToArray();

    public static readonly VocabularyEntry[] AdditionalEntries = MissingEntries.Select(row => VocabularyEntry.Create(
        row.Bundle.SeedBase + 1000 + row.Item.Key, row.Bundle.LanguageId, row.Bundle.Code + "-" + row.Item.Code,
        row.Item.Term, row.Item.Reading, null, true, 300 + row.Bundle.SortOrder * 200 + row.Item.Key, PublishedAt)).ToArray();
    public static readonly VocabularySense[] AdditionalSenses = MissingEntries.Select(row => VocabularySense.Create(
        row.Bundle.SeedBase + 1200 + row.Item.Key, row.Bundle.SeedBase + 1000 + row.Item.Key,
        row.Item.Code, row.Item.PartOfSpeech, 0, PublishedAt)).ToArray();
    public static readonly VocabularySenseTranslation[] AdditionalSenseTranslations = MissingEntries.SelectMany(row => new[]
    {
        VocabularySenseTranslation.Create(row.Bundle.SeedBase + 1400 + row.Item.Key,
            row.Bundle.SeedBase + 1200 + row.Item.Key, "vi", row.Item.VietnameseMeaning, null, PublishedAt),
        VocabularySenseTranslation.Create(row.Bundle.SeedBase + 1600 + row.Item.Key,
            row.Bundle.SeedBase + 1200 + row.Item.Key, "en", row.Item.EnglishMeaning, null, PublishedAt)
    }).ToArray();
    public static readonly LearningTopic[] TopicRows = Bundles.Select(bundle => LearningTopic.Create(bundle.SeedBase,
        bundle.LanguageId, bundle.Code, bundle.NativeName, true, bundle.SortOrder, PublishedAt)).ToArray();
    public static readonly LearningTopicTranslation[] TranslationRows = Bundles.SelectMany(bundle => new[]
    {
        LearningTopicTranslation.Create(bundle.SeedBase + 1, bundle.SeedBase, "vi", bundle.VietnameseName, bundle.VietnameseIntroduction, PublishedAt),
        LearningTopicTranslation.Create(bundle.SeedBase + 2, bundle.SeedBase, "en", bundle.EnglishName, bundle.EnglishIntroduction, PublishedAt)
    }).ToArray();
    public static readonly LearningTopicItem[] ItemRows = BuildItems();
    public static readonly PronunciationRule[] AdditionalRules = Bundles.SelectMany(bundle => TimeAndCalendarRuleSeedData.Rows
        .Where(rule => rule.Language == bundle.Language && rule.Topic == bundle.Code)
        .Select(rule => PronunciationRule.Create(bundle.SeedBase + 2000 + rule.Key, bundle.LanguageId,
            bundle.Code + "-" + rule.Code, rule.NativeName, true, 18 + (bundle.SortOrder - 1) * 6 + rule.Key, PublishedAt))).ToArray();
    public static readonly PronunciationRuleTranslation[] AdditionalRuleTranslations = Bundles.SelectMany(bundle => TimeAndCalendarRuleSeedData.Rows
        .Where(rule => rule.Language == bundle.Language && rule.Topic == bundle.Code).SelectMany(rule => new[]
        {
            PronunciationRuleTranslation.Create(bundle.SeedBase + 2100 + rule.Key * 2, bundle.SeedBase + 2000 + rule.Key,
                "vi", rule.VietnameseName, rule.VietnameseExplanation, rule.VietnameseNote, PublishedAt),
            PronunciationRuleTranslation.Create(bundle.SeedBase + 2101 + rule.Key * 2, bundle.SeedBase + 2000 + rule.Key,
                "en", rule.EnglishName, rule.EnglishExplanation, rule.EnglishNote, PublishedAt)
        })).ToArray();
    public static readonly LearningTopicRule[] RuleLinkRows = Bundles.SelectMany(bundle => TimeAndCalendarRuleSeedData.Rows
        .Where(rule => rule.Language == bundle.Language && rule.Topic == bundle.Code).Select(rule => LearningTopicRule.Create(
            bundle.SeedBase + 400 + rule.Key, TopicRows.Single(topic => topic.Id == bundle.SeedBase),
            AdditionalRules.Single(source => source.Id == bundle.SeedBase + 2000 + rule.Key), rule.Key, PublishedAt))).ToArray();

    private static LearningTopicItem[] BuildItems()
    {
        var entries = ExistingEntries.Concat(AdditionalEntries).ToDictionary(entry => (entry.LanguageId, entry.Term));
        return Bundles.SelectMany(bundle => bundle.Items.Select(item => LearningTopicItem.Create(bundle.SeedBase + 100 + item.Key,
            TopicRows.Single(topic => topic.Id == bundle.SeedBase), entries[(bundle.LanguageId, item.Term)], item.DisplayText,
            item.Alternatives, item.Key, PublishedAt))).ToArray();
    }
}
