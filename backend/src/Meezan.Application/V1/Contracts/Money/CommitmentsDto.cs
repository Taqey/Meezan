namespace Meezan.Application.V1.Contracts.Money;

public sealed record CommitmentsDto(
    decimal MonthlyReserve,
    decimal ReservedNow,
    IReadOnlyList<CommitmentDto> Items,
    decimal? ShortBy = null);
