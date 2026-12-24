namespace Meezan.Application.Features.Funds.Common.Dtos;

public sealed record FundPickDto(
    string Code,
    string Name,
    string? Logo = null,
    decimal? ReturnYtd = null);
