using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.LearningTopicPractice;

namespace Api.Contracts.LearningTopicPractice;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record AnswerLearningTopicPracticeQuestionRequest
{
    [JsonRequired, Range(0, LearningTopicPracticeQuestion.MaxOptions - 1)] public int SelectedOptionIndex { get; init; }
    [JsonRequired, Range(1, long.MaxValue)] public long Version { get; init; }
}
