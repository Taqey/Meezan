namespace Meezan.Application.V1.Contracts.Assistant;

public sealed record FundPickDto(
    string Code,
    string Name,
    string? Logo = null,
    decimal? Return1Y = null);
