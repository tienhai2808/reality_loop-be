using Domain.LearningTopics;
using Domain.Vocabulary;

namespace Application.ListeningPractice.Models;

public sealed record ListeningPracticeCandidate(LearningTopicItem Item, VocabularyEntry Entry, IReadOnlyList<string> Distractors);
