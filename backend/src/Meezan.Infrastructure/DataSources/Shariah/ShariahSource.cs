using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Infrastructure.DataSources.Shariah.Responses;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.DataSources.Shariah;

/// <summary>Fetches core activity compliance and pure financial ratios only from the merged Shariah feed (no third-party board opinions or PDF links).</summary>
internal sealed class ShariahSource(ShariahApiClient client, ILogger<ShariahSource> logger) : IShariahSource
{
    public async Task<IReadOnlyList<SourceShariah>> GetAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var items = await client.FetchMergedStocksAsync(cancellationToken);
            return [.. items.GroupBy(x => x.Symbol.Trim().ToUpperInvariant()).Select(x => ToSource(x.Key, x.Last()))];
        }
        catch (Exception exception) when (exception is HttpRequestException or System.Text.Json.JsonException || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
        {
            logger.LogWarning("The Shariah feed gave nothing ({Error}).", exception.GetType().Name);
            return [];
        }
    }

    private static SourceShariah ToSource(string ticker, ShariahStockResponse item) => new(
        ticker,
        item.CoreActivityCompliant,
        Clean(item.CategoryAr, 200),
        Clean(item.Category, 200),
        Percent(item.SpHaramEarningPercentage),
        Percent(item.LoansPercentage),
        Percent(item.HaramEarningsPercentage),
        item.AaoifiHaramEarningPerShare is >= 0 ? item.AaoifiHaramEarningPerShare : null,
        []);

    private static decimal? Percent(decimal? value) => value is >= 0 and < 10000 ? value : null;

    private static string? Clean(string? text, int longest) => string.IsNullOrWhiteSpace(text) ? null : text.Trim()[..Math.Min(text.Trim().Length, longest)];
}
