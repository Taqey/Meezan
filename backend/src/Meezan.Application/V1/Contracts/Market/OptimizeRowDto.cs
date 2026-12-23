namespace Meezan.Application.V1.Contracts.Market;

public sealed record OptimizeRowDto(
    string Ticker,
    string Name,
    decimal Percent,
    int Shares,
    decimal Cost);
