using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Application.Reading.Models;
using Domain.Common;

namespace Api.Contracts.Reading;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CheckReadingPracticeRequest
{
    [JsonRequired, Range(1, long.MaxValue)] public long PassageVersion { get; init; }
    [StringLength(LanguageTag.MaxLength, MinimumLength = 2)] public string? Locale { get; init; }
    [JsonRequired, Required, MinLength(1), MaxLength(ReadingPracticeLimits.MaxAnswers)]
    public ReadingAnswerRequest[] Answers { get; init; } = [];
}
