namespace Meezan.Application.Features.Indices.Common.Dtos;

public sealed record IndexRowDto(
    string Code,
    string Name,
    int Stocks,
    decimal? Value = null,
    decimal? ChangePct = null);
