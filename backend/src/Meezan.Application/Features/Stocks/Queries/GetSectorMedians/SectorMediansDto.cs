namespace Meezan.Application.Features.Stocks.Queries.GetSectorMedians;

public sealed record SectorMediansDto(
    string Sector,
    int Stocks,
    decimal? Pe = null,
    decimal? Peg = null,
    decimal? Pb = null);
