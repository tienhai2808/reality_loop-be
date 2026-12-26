using System.ComponentModel.DataAnnotations;
using Domain.ReadingPractice;

namespace Api.Contracts.ReadingPractice;

public sealed record GetReadingPracticeSessionsRequest
{
    [StringLength(64, MinimumLength = 1)] public string? PassageCode { get; init; }
    [EnumDataType(typeof(ReadingPracticeSessionStatus))] public ReadingPracticeSessionStatus? Status { get; init; }
    [Range(1, 100)] public int PageSize { get; init; } = 20;
    [StringLength(19, MinimumLength = 1)] public string? Before { get; init; }
}
