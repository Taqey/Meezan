namespace Meezan.Infrastructure.DataSources.Catalog;

/// <summary>Every share, or some indices, in one answer; two indices come over a socket.</summary>
public static class MarketScanProvider
{
    public const string Name = "TradingView";
    public const string Url = "https://scanner.tradingview.com/egypt/scan";
    public const string SocketUrl = "wss://data.tradingview.com/socket.io/websocket";
    public const string Origin = "https://www.tradingview.com";
}
