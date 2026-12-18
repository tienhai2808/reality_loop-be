using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.LearningTopicPractice;

namespace Api.Contracts.LearningTopicPractice;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CreateLearningTopicPracticeSessionRequest
{
    [JsonRequired, Required, StringLength(64, MinimumLength = 1)] public string TopicCode { get; init; } = null!;
    [JsonRequired] public Guid RequestId { get; init; }
    [Range(LearningTopicPracticeSession.MinQuestions, LearningTopicPracticeSession.MaxQuestions)]
    public int QuestionCount { get; init; } = 10;
}
