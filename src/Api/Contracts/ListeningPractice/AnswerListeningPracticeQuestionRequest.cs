using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.ListeningPractice;

namespace Api.Contracts.ListeningPractice;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record AnswerListeningPracticeQuestionRequest
{
    [JsonRequired, Range(0, ListeningPracticeQuestion.MaxOptions - 1)] public int SelectedOptionIndex { get; init; }
    [JsonRequired, Range(1, long.MaxValue)] public long Version { get; init; }
}
