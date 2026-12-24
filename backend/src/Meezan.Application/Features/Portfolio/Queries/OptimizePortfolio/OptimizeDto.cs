namespace Meezan.Application.Features.Portfolio.Queries.OptimizePortfolio;

public sealed record OptimizeDto(
    decimal Used,
    decimal Cash,
    IReadOnlyList<OptimizeRowDto> Rows,
    decimal Volatility,
    decimal Sharpe,
    bool Fallback,
    IReadOnlyList<string> Skipped);
