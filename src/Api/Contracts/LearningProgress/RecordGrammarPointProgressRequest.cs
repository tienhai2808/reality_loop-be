using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Application.LearningProgress.Models;

namespace Api.Contracts.LearningProgress;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record RecordGrammarPointProgressRequest
{
    [JsonRequired, EnumDataType(typeof(GrammarPointProgressAction))]
    public GrammarPointProgressAction Action { get; init; }
    [JsonRequired, Range(0, long.MaxValue)] public long Version { get; init; }
}
