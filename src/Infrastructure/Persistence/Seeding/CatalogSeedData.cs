using Infrastructure.Persistence.Seeding.LearningTopics;
using Domain.Languages;
using Domain.WritingSystems;
using Domain.Vocabulary;
using Domain.Grammar;
using Domain.Pronunciation;
using Domain.Handwriting;

namespace Infrastructure.Persistence.Seeding;

internal static class CatalogSeedData
{
    public static readonly Language[] LanguageRows = [.. Japanese.FoundationSeedData.LanguageRows, .. German.FoundationSeedData.LanguageRows];
    public static readonly LanguageTranslation[] LanguageTranslationRows = [.. Japanese.FoundationSeedData.LanguageTranslationRows, .. German.FoundationSeedData.LanguageTranslationRows];
    public static readonly WritingSystem[] WritingSystemRows = [.. Japanese.FoundationSeedData.WritingSystemRows, .. German.FoundationSeedData.WritingSystemRows];
    public static readonly WritingSystemTranslation[] WritingSystemTranslationRows = [.. Japanese.FoundationSeedData.WritingSystemTranslationRows, .. German.FoundationSeedData.WritingSystemTranslationRows];
    public static readonly WritingSystemItem[] WritingSystemItemRows = [.. Japanese.FoundationSeedData.WritingSystemItemRows, .. German.FoundationSeedData.WritingSystemItemRows];
    public static readonly WritingSystemItemReading[] WritingSystemItemReadingRows = [.. Japanese.FoundationSeedData.WritingSystemItemReadingRows, .. German.FoundationSeedData.WritingSystemItemReadingRows];
    public static readonly VocabularyEntry[] VocabularyEntryRows = [.. Japanese.VocabularySeedData.EntryRows, .. German.VocabularySeedData.EntryRows, .. LearningTopicSeedData.AdditionalEntries, .. TimeAndCalendarSeedData.AdditionalEntries, .. EverydayTopicSeedData.AdditionalEntries];
    public static readonly VocabularySense[] VocabularySenseRows = [.. Japanese.VocabularySeedData.SenseRows, .. German.VocabularySeedData.SenseRows, .. LearningTopicSeedData.AdditionalSenses, .. TimeAndCalendarSeedData.AdditionalSenses, .. EverydayTopicSeedData.AdditionalSenses];
    public static readonly VocabularySenseTranslation[] VocabularySenseTranslationRows = [.. Japanese.VocabularySeedData.TranslationRows, .. German.VocabularySeedData.TranslationRows, .. LearningTopicSeedData.AdditionalSenseTranslations, .. TimeAndCalendarSeedData.AdditionalSenseTranslations, .. EverydayTopicSeedData.AdditionalSenseTranslations];
    public static readonly GrammarPoint[] GrammarPointRows = [.. Japanese.GrammarSeedData.PointRows, .. German.GrammarSeedData.PointRows];
    public static readonly GrammarPointTranslation[] GrammarPointTranslationRows = [.. Japanese.GrammarSeedData.TranslationRows, .. German.GrammarSeedData.TranslationRows];
    public static readonly PronunciationRule[] PronunciationRuleRows = [.. Japanese.PronunciationSeedData.RuleRows, .. German.PronunciationSeedData.RuleRows, .. LearningTopicSeedData.AdditionalRules, .. TimeAndCalendarSeedData.AdditionalRules, .. EverydayTopicSeedData.AdditionalRules];
    public static readonly PronunciationRuleTranslation[] PronunciationRuleTranslationRows = [.. Japanese.PronunciationSeedData.TranslationRows, .. German.PronunciationSeedData.TranslationRows, .. LearningTopicSeedData.AdditionalRuleTranslations, .. TimeAndCalendarSeedData.AdditionalRuleTranslations, .. EverydayTopicSeedData.AdditionalRuleTranslations];
    public static readonly PronunciationExample[] PronunciationExampleRows = [.. Japanese.PronunciationSeedData.ExampleRows, .. German.PronunciationSeedData.ExampleRows];
    public static readonly HandwritingTemplate[] HandwritingTemplateRows = [.. Japanese.HandwritingSeedData.Templates, .. German.HandwritingSeedData.Templates];
}
