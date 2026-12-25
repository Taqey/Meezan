using Meezan.Domain.Services.Portfolio;

namespace Meezan.Application.Features.Portfolio.Queries.OptimizePortfolio;

internal static class OptimizeModels
{
    public static OptimizeModelDto ToDto(PortfolioResult result, IReadOnlyDictionary<string, string> names) => new(
        result.Used,
        result.Cash,
        [.. result.Rows.Select(r => new OptimizeRowDto(r.Ticker, names.GetValueOrDefault(r.Ticker, r.Ticker), (decimal)r.Percent, r.Shares, r.Cost))],
        (decimal)result.ExpectedReturn,
        (decimal)result.Volatility,
        (decimal)result.Sharpe,
        result.Fallback);
}
