namespace Meezan.Infrastructure.DataSources.Stocks.Quotes;

/// <summary>Our ticker to the name a source uses, where they differ.</summary>
internal static class TickerAliases
{
    public static readonly IReadOnlyDictionary<string, string> MarketScan = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["ACRO"] = "EGS3E071C013-EGP",
        ["EKHO"] = "VLMR",
        ["MKIT"] = "EGS659O1C015"
    };

    public static readonly IReadOnlyDictionary<string, string> StockTable = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["FERC"] = "EGS385S1C012",
        ["AIHC"] = "AIH"
    };
}
