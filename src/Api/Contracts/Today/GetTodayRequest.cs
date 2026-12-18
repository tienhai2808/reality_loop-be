using System.ComponentModel.DataAnnotations;

namespace Api.Contracts.Today;

public sealed record GetTodayRequest
{
    [Range(1, 20)] public int ContinueLimit { get; init; } = 5;
}
