using Meezan.Application.Features.Portfolio.Common.Dtos;

namespace Meezan.Application.Features.Portfolio.Queries.OptimizePortfolio;

/// <summary>The split of the single index model, with the one of the constant correlation model beside it.</summary>
/// <param name="Skipped">Tickers of <paramref name="Refused"/>, for older apps.</param>
/// <param name="SafeRate">The yearly rate both are measured against, after tax.</param>
public sealed record OptimizeDto(
    decimal Used,
    decimal Cash,
    IReadOnlyList<OptimizeRowDto> Rows,
    decimal ExpectedReturn,
    decimal Volatility,
    decimal Sharpe,
    bool Fallback,
    IReadOnlyList<string> Skipped,
    OptimizeModelDto Correlated,
    IReadOnlyList<RefusedStockDto> Refused,
    decimal SafeRate);
