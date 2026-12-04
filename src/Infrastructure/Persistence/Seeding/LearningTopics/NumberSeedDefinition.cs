namespace Infrastructure.Persistence.Seeding.LearningTopics;

internal sealed record NumberSeedDefinition(int Key, long Value, string Term, string? Reading, string[] Alternatives);
