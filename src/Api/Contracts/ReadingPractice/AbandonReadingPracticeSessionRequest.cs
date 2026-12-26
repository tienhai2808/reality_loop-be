using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Api.Contracts.ReadingPractice;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record AbandonReadingPracticeSessionRequest
{
    [JsonRequired, Range(1, long.MaxValue)] public long Version { get; init; }
}
