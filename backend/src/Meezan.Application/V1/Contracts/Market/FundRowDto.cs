namespace Meezan.Application.V1.Contracts.Market;

public sealed record FundRowDto(
    string Code,
    string Name,
    string? Logo = null,
    decimal? Metric = null);
