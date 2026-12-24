namespace Meezan.Application.Features.DataSources.Common.Models;

/// <param name="Dividends">Null when this source does not tell.</param>
public sealed record SourceStockQuote(string Ticker, decimal Price, decimal? ChangePct, decimal? Open, decimal? High, decimal? Low, decimal? MarketCap, decimal? Pe, decimal? Pb, string Source, IReadOnlyList<SourceDividend>? Dividends = null);
