using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Api.Contracts.LearningLessons;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record AbandonLearningLessonSessionRequest
{
    [JsonRequired, Range(1, long.MaxValue)] public long Version { get; init; }
}
