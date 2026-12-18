using Domain.LearningTopicPractice;

namespace Application.LearningTopicPractice.Queries.GetLearningTopicPracticeSessions;

public sealed record GetLearningTopicPracticeSessionsQuery(long ProfileId, string? TopicCode = null,
    LearningTopicPracticeSessionStatus? Status = null, int PageSize = 20, string? Before = null);
