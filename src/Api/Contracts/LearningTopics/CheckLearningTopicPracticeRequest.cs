using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Api.Contracts.LearningTopics;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CheckLearningTopicPracticeRequest
{
    [JsonRequired, Required, MinLength(5), MaxLength(10)]
    public LearningTopicAnswerRequest[] Answers { get; init; } = [];
}
