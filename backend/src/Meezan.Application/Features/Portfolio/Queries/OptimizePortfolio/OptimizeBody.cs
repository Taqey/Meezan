namespace Meezan.Application.Features.Portfolio.Queries.OptimizePortfolio;

public sealed record OptimizeBody(
    IReadOnlyList<string> Tickers,
    decimal Amount,
    decimal CapPercent);
