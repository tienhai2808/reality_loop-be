using System.ComponentModel.DataAnnotations;
using Domain.ListeningPractice;

namespace Api.Contracts.ListeningPractice;

public sealed record GetListeningPracticeSessionsRequest
{
    [StringLength(64, MinimumLength = 1)] public string? TopicCode { get; init; }
    [EnumDataType(typeof(ListeningPracticeSessionStatus))] public ListeningPracticeSessionStatus? Status { get; init; }
    [Range(1, 100)] public int PageSize { get; init; } = 20;
    [StringLength(19, MinimumLength = 1)] public string? Before { get; init; }
}
