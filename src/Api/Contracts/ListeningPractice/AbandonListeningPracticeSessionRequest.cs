using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Api.Contracts.ListeningPractice;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record AbandonListeningPracticeSessionRequest
{
    [JsonRequired, Range(1, long.MaxValue)] public long Version { get; init; }
}
