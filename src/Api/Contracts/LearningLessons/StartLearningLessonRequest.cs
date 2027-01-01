using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Api.Contracts.LearningLessons;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record StartLearningLessonRequest
{
    [JsonRequired, Range(1, long.MaxValue)] public long LessonId { get; init; }
    [JsonRequired, Range(1, long.MaxValue)] public long LessonVersion { get; init; }
    [JsonRequired] public Guid RequestId { get; init; }
}
