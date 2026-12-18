using System.ComponentModel.DataAnnotations;
using Domain.Common;

namespace Api.Contracts.Reading;

public sealed record GetReadingQuestionsRequest
{
    [Range(1, long.MaxValue)] public long PassageVersion { get; init; }
    [StringLength(LanguageTag.MaxLength, MinimumLength = 2)] public string? Locale { get; init; }
    [Range(1, 100)] public int PageSize { get; init; } = 20;
    [StringLength(30, MinimumLength = 1)] public string? After { get; init; }
}
