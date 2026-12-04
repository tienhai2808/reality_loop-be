namespace Application.LearningTopics.Models;

public sealed record LearningTopicItemDto(string Id, string VocabularyEntryId, string DisplayText, string Term,
    string Reading, string? AudioUrl, IReadOnlyList<string> AlternativeReadings, int SortOrder,
    long Version, long VocabularyVersion);
