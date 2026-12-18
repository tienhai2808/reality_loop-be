using Domain.ListeningPractice;

namespace Application.ListeningPractice.Models;

public sealed record ListeningPracticeOptionsDto(string LearningProfileId, string LanguageId, string LanguageCode,
    string ExplanationLanguage, IReadOnlyList<ListeningPracticeTopicOptionDto> Topics)
{
    public int MinQuestionCount => ListeningPracticeSession.MinQuestions;
    public int MaxQuestionCount => ListeningPracticeSession.MaxQuestions;
    public int DefaultQuestionCount => ListeningPracticeSession.MaxQuestions;
}

