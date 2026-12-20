namespace Meezan.Application.Features.Stocks.RemovalCandidates.Services;

public static class StockTickerListNormalizer
{
    public static List<string> Normalize(List<string>? tickers) =>
        (tickers ?? new List<string>())
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Select(t => t.Trim().ToUpperInvariant())
            .Distinct()
            .ToList();
}
