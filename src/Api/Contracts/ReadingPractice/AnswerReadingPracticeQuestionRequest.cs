using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.ReadingPractice;

namespace Api.Contracts.ReadingPractice;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record AnswerReadingPracticeQuestionRequest
{
    [JsonRequired, Range(0, Domain.Reading.ReadingQuestion.MaxOptions - 1)] public int SelectedOptionIndex { get; init; }
    [JsonRequired, Range(1, long.MaxValue)] public long Version { get; init; }
}
