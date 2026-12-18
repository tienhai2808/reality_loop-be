using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.Common;
using Domain.Reading;

namespace Api.Contracts.Reading;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ReadingAnswerRequest
{
    [JsonRequired, Required, StringLength(19, MinimumLength = 1)] public string QuestionId { get; init; } = "";
    [JsonRequired, Range(0, ReadingQuestion.MaxOptions - 1)] public int SelectedOptionIndex { get; init; }
    [JsonRequired, Range(1, long.MaxValue)] public long Version { get; init; }
    [JsonRequired, Required, StringLength(LanguageTag.MaxLength, MinimumLength = 2)] public string TranslationLocale { get; init; } = "";
    [JsonRequired, Range(1, long.MaxValue)] public long TranslationVersion { get; init; }
}
