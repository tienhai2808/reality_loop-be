using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Api.Contracts.LearningTopics;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CreateLearningTopicPracticeRequest
{
    [Range(5, 10)] public int QuestionCount { get; init; } = 5;
}
