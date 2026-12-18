using Domain.LearningTopicPractice;

namespace Application.LearningTopicPractice.Models;

public sealed record LearningTopicPracticeOptionsDto(string LearningProfileId, string LanguageId, string LanguageCode,
    string ExplanationLanguage, IReadOnlyList<LearningTopicPracticeTopicOptionDto> Topics)
{
    public int MinQuestionCount => LearningTopicPracticeSession.MinQuestions;
    public int MaxQuestionCount => LearningTopicPracticeSession.MaxQuestions;
    public int DefaultQuestionCount => LearningTopicPracticeSession.MaxQuestions;
}

