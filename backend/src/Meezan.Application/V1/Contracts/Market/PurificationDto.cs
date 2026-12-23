namespace Meezan.Application.V1.Contracts.Market;

public sealed record PurificationDto(
    decimal Amount,
    IReadOnlyList<string> Missing,
    decimal? Rate = null);
