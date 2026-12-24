namespace Meezan.Application.Features.Portfolio.Queries.OptimizePortfolio;

public sealed record OptimizeRowDto(
    string Ticker,
    string Name,
    decimal Percent,
    int Shares,
    decimal Cost);
