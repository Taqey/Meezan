namespace Meezan.Application.Features.Portfolio.Queries.OptimizePortfolio;

/// <summary>One way to split the amount. Percentages are percent points; the return and the volatility are for a year.</summary>
public sealed record OptimizeModelDto(
    decimal Used,
    decimal Cash,
    IReadOnlyList<OptimizeRowDto> Rows,
    decimal ExpectedReturn,
    decimal Volatility,
    decimal Sharpe,
    bool Fallback);
