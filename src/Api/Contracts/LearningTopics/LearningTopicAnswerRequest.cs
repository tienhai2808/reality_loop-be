using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.LearningTopics;

namespace Api.Contracts.LearningTopics;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record LearningTopicAnswerRequest
{
    [JsonRequired, Required, StringLength(19)] public string ItemId { get; init; } = "";
    [JsonRequired, Required, StringLength(LearningTopicItem.AnswerMaxLength)] public string Answer { get; init; } = "";
    [JsonRequired, Range(1, long.MaxValue)] public long Version { get; init; }
    [JsonRequired, Range(1, long.MaxValue)] public long VocabularyVersion { get; init; }
}
