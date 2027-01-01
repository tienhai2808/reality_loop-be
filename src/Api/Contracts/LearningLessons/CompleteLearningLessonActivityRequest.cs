using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Api.Contracts.LearningLessons;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CompleteLearningLessonActivityRequest
{
    [JsonRequired, Range(1, long.MaxValue)] public long Version { get; init; }
    [Range(1, long.MaxValue)] public long? ResultId { get; init; }
    [Range(1, long.MaxValue)] public long? CharacterId { get; init; }
}
