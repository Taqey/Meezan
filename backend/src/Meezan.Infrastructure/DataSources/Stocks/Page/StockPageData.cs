namespace Meezan.Infrastructure.DataSources.Stocks.Page;

/// <summary>
/// What the page of one stock says.
/// All fields are nullable — the scraper sets only what it could parse.
/// </summary>
public record StockPageData(
    string Ticker,
    decimal? NominalValue,
    decimal? MarketValue,
    decimal? BookValue,
    decimal? PbRatio,
    decimal? Eps,
    decimal? PeRatio,
    decimal? SharesOutstanding = null,
    string? Currency = null,
    decimal? High = null,
    decimal? Low = null,
    decimal? Open = null,
    decimal? ClosingPrice = null,
    string? SourceLastUpdateText = null,
    bool IsNotFound = false
);
