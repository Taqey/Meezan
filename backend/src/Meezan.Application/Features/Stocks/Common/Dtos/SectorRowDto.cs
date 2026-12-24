namespace Meezan.Application.Features.Stocks.Common.Dtos;

public sealed record SectorRowDto(
    int Id,
    string Name,
    string Icon,
    int Stocks,
    decimal? ChangePct = null);
