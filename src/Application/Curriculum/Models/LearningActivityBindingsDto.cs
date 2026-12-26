namespace Application.Curriculum.Models;

public sealed record LearningActivityBindingsDto(string? WritingSystemId, string? WritingSystemItemId,
    string? PronunciationRuleId, string? VocabularyEntryId, string? VocabularySenseId, string? GrammarPointId,
    string? LearningTopicId, string? ReadingPassageId);
