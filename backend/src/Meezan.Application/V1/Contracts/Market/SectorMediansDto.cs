namespace Meezan.Application.V1.Contracts.Market;

public sealed record SectorMediansDto(
    string Sector,
    int Stocks,
    decimal? Pe = null,
    decimal? Peg = null,
    decimal? Pb = null);
