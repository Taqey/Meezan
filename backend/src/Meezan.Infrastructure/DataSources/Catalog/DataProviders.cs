namespace Meezan.Infrastructure.DataSources.Catalog;

/// <summary>
/// The sites we read from: the only file that knows their names and addresses. Everything else is called after the data it brings.
/// A name is stored beside each number and shown to the admin, so changing one is a data change.
/// </summary>
public static class DataProviders
{
    /// <summary>Every share, or some indices, in one answer; two indices come over a socket.</summary>
    public static class MarketScan
    {
        public const string Name = "TradingView";
        public const string Url = "https://scanner.tradingview.com/egypt/scan";
        public const string SocketUrl = "wss://data.tradingview.com/socket.io/websocket";
        public const string Origin = "https://www.tradingview.com";
    }

    /// <summary>A table of companies: price and change only.</summary>
    public static class StockTable
    {
        public const string Name = "Starta";
        public const string Url = "https://startamarkets.com/companies";
    }

    /// <summary>A page for each stock: price and accounts.</summary>
    public static class StockPages
    {
        public const string Name = "Mubasher";
        public const string Url = "https://www.mubasher.info/markets/EGX/stocks/";
    }

    /// <summary>The list, price history, analysis and rivals of the funds.</summary>
    public static class Funds
    {
        public const string Name = "SNDUK";
        public const string Url = "https://snduk.com/api/trpc/";
        public const string Referrer = "https://snduk.com/eg/funds?lang=ar";
    }

    /// <summary>One file with what the Shariah boards say about each stock.</summary>
    public static class Shariah
    {
        public const string Url = "https://stocks.templatesnippet.com/data/stocks_merged.json";
    }
}
