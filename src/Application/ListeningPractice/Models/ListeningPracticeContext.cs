using Domain.Languages;
using Domain.LearningProfiles;
using Domain.LearningTopics;

namespace Application.ListeningPractice.Models;

public sealed record ListeningPracticeContext(LearningProfile Profile, Language Language, LearningTopic Topic);
