using System.Text.Json;

namespace Meezan.Infrastructure.DataSources.Stocks.Quotes.Bulk;

internal static class TradingViewScannerParser
{
    public static (decimal Pivot, decimal R1, decimal R2, decimal S1, decimal S2)? ComputeNextSessionPivot(
        decimal? high,
        decimal? low,
        decimal? close)
    {
        if (high is null || low is null || close is null) return null;
        if (high <= 0m || low <= 0m || close <= 0m || high < low) return null;

        var h = high.Value;
        var l = low.Value;
        var c = close.Value;
        var pivot = (h + l + c) / 3m;
        var r1 = 2m * pivot - l;
        var s1 = Math.Max(0.01m, 2m * pivot - h);
        var r2 = pivot + (h - l);
        var s2 = Math.Max(0.01m, pivot - (h - l));

        return (
            Math.Round(pivot, 2, MidpointRounding.AwayFromZero),
            Math.Round(r1, 2, MidpointRounding.AwayFromZero),
            Math.Round(r2, 2, MidpointRounding.AwayFromZero),
            Math.Round(s1, 2, MidpointRounding.AwayFromZero),
            Math.Round(s2, 2, MidpointRounding.AwayFromZero)
        );
    }

    public static List<TvStockQuote> ParseScannerResponse(string json)
    {
        var list = new List<TvStockQuote>();
        if (string.IsNullOrWhiteSpace(json)) return list;

        using var doc = JsonDocument.Parse(json);
        if (!doc.RootElement.TryGetProperty("data", out var dataEl) ||
            dataEl.ValueKind != JsonValueKind.Array)
            return list;

        foreach (var row in dataEl.EnumerateArray())
        {
            if (!row.TryGetProperty("d", out var dEl) ||
                dEl.ValueKind != JsonValueKind.Array ||
                dEl.GetArrayLength() < 4)
                continue;

            var ticker = dEl[0].GetString()?.Trim();
            if (string.IsNullOrWhiteSpace(ticker)) continue;

            decimal? close = ReadNullableDecimal(dEl[1]);
            decimal? change = ReadNullableDecimal(dEl[2]);
            decimal? marketCap = ReadNullableDecimal(dEl[3]);
            string? currency = dEl.GetArrayLength() > 4 && dEl[4].ValueKind == JsonValueKind.String
                ? dEl[4].GetString()
                : "EGP";
            decimal? pe = dEl.GetArrayLength() > 5 ? ReadNullableDecimal(dEl[5]) : null;
            decimal? pb = dEl.GetArrayLength() > 6 ? ReadNullableDecimal(dEl[6]) : null;
            decimal? open = dEl.GetArrayLength() > 7 ? ReadNullableDecimal(dEl[7]) : null;
            decimal? high = dEl.GetArrayLength() > 8 ? ReadNullableDecimal(dEl[8]) : null;
            decimal? low = dEl.GetArrayLength() > 9 ? ReadNullableDecimal(dEl[9]) : null;

            list.Add(new TvStockQuote(ticker.ToUpperInvariant(), close, change, marketCap, currency, pe, pb, open, high, low));
        }

        return list;
    }

    private static decimal? ReadNullableDecimal(JsonElement el) =>
        el.ValueKind == JsonValueKind.Number && el.TryGetDecimal(out var v) ? v : null;
}
