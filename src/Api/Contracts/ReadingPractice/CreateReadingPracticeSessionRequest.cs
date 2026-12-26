using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.ReadingPractice;

namespace Api.Contracts.ReadingPractice;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CreateReadingPracticeSessionRequest
{
    [JsonRequired, Required, StringLength(64, MinimumLength = 1)] public string PassageCode { get; init; } = null!;
    [JsonRequired, Range(1, long.MaxValue)] public long PassageVersion { get; init; }
    [JsonRequired] public Guid RequestId { get; init; }
    [Range(ReadingPracticeSession.MinQuestions, ReadingPracticeSession.MaxQuestions)]
    public int QuestionCount { get; init; } = 5;
}
