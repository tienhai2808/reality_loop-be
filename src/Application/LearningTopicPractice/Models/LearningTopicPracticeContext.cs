using Domain.Languages;
using Domain.LearningProfiles;
using Domain.LearningTopics;

namespace Application.LearningTopicPractice.Models;

public sealed record LearningTopicPracticeContext(LearningProfile Profile, Language Language, LearningTopic Topic);
