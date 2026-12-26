using Domain.ReadingPractice;

namespace Application.ReadingPractice.Models;

public sealed record ReadingPracticeOptionsDto(string LearningProfileId, string LanguageId, string LanguageCode,
    string ExplanationLanguage, IReadOnlyList<ReadingPracticePassageOptionDto> Passages, string? NextCursor)
{
    public int MinQuestionCount => ReadingPracticeSession.MinQuestions;
    public int MaxQuestionCount => ReadingPracticeSession.MaxQuestions;
    public int DefaultQuestionCount => 5;
}
