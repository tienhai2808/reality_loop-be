using Domain.LearningTopics;
using Domain.Vocabulary;

namespace Application.LearningTopicPractice.Models;

public sealed record LearningTopicPracticeCandidate(LearningTopicItem Item, VocabularyEntry Entry, IReadOnlyList<string> Distractors);
