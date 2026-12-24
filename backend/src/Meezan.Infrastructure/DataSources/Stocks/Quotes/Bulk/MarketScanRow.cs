using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Infrastructure.DataSources.Stocks.Quotes.Bulk;

public sealed record MarketScanRow(
    string Ticker,
    decimal? Close,
    decimal? ChangePct,
    decimal? MarketCap,
    string? Currency,
    decimal? PeRatio,
    decimal? PbRatio,
    decimal? Open = null,
    decimal? High = null,
    decimal? Low = null,
    IReadOnlyList<SourceDividend>? Dividends = null);
