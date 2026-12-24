using System.Text.Json;

namespace Meezan.Infrastructure.DataSources.Stocks.Quotes.Bulk;

public static class MarketScanParser
{
    public static List<MarketScanRow> ParseScannerResponse(string json)
    {
        var list = new List<MarketScanRow>();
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

            list.Add(new MarketScanRow(ticker.ToUpperInvariant(), close, change, marketCap, currency, pe, pb, open, high, low));
        }

        return list;
    }

    private static decimal? ReadNullableDecimal(JsonElement el) =>
        el.ValueKind == JsonValueKind.Number && el.TryGetDecimal(out var v) ? v : null;
}
