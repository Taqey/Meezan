using Meezan.Application.Common.Interfaces.Caching.V1;

namespace Meezan.Application.V1.Admin.Common;

/// <summary>Which cached answers one market change touches.</summary>
public static class MarketTags
{
    /// <summary>Its own pages, the lists, and the sector and index figures that are computed from it.</summary>
    public static string[] ForStocks(IEnumerable<string> tickers) => [CacheTags.Stocks, CacheTags.Sectors, CacheTags.Indices, .. tickers.Select(CacheTags.Stock)];

    public static string[] ForShariah(IEnumerable<string> tickers) => [CacheTags.Stocks, CacheTags.Shariah, .. tickers.Select(CacheTags.Stock)];
}
