using Domain.LearningTopics;
using Domain.Vocabulary;

namespace Application.LearningTopics.Models;

public sealed record LearningTopicPracticeCandidate
{
    public required LearningTopicItem Item { get; init; }
    public required VocabularyEntry Entry { get; init; }
}
