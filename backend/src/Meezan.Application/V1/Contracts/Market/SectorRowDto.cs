namespace Meezan.Application.V1.Contracts.Market;

public sealed record SectorRowDto(
    int Id,
    string Name,
    string Icon,
    int Stocks,
    decimal? ChangePct = null);
