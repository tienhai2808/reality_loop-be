using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.ListeningPractice;

namespace Api.Contracts.ListeningPractice;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CreateListeningPracticeSessionRequest
{
    [JsonRequired, Required, StringLength(64, MinimumLength = 1)] public string TopicCode { get; init; } = null!;
    [JsonRequired] public Guid RequestId { get; init; }
    [Range(ListeningPracticeSession.MinQuestions, ListeningPracticeSession.MaxQuestions)]
    public int QuestionCount { get; init; } = 10;
}
