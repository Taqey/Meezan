namespace Meezan.Application.Features.Commitments.Common.Dtos;

public sealed record CommitmentsDto(
    decimal MonthlyReserve,
    decimal ReservedNow,
    IReadOnlyList<CommitmentDto> Items,
    decimal? ShortBy = null);
