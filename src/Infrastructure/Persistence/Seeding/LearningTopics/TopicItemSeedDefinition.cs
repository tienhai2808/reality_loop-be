using Domain.Vocabulary;

namespace Infrastructure.Persistence.Seeding.LearningTopics;

// Explicit keys keep Snowflake identities stable when content is reordered or extended.
internal sealed record TopicItemSeedDefinition(int Key, string Code, string DisplayText, string Term,
    string? Reading, PartOfSpeech PartOfSpeech, string VietnameseMeaning, string EnglishMeaning,
    string[] Alternatives);
