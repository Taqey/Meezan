namespace Meezan.Domain.Services;

public sealed record SectorStockCalcItem(
    string Ticker,
    decimal RawWeight,
    decimal ReturnRate,
    decimal ChangePct,
    decimal Price);
