namespace Meezan.Application.Features.Funds.Common.Dtos;

public sealed record FundRowDto(
    string Code,
    string Name,
    string? Logo = null,
    decimal? Metric = null);
