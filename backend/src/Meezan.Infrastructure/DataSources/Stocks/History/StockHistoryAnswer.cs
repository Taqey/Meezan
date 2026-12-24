using Meezan.Application.Common;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Models;
using System.Text.Json;

namespace Meezan.Infrastructure.DataSources.Stocks.History;

/// <summary>Reads the messages of one chart until the source says it is complete.</summary>
public sealed class StockHistoryAnswer
{
    private const int LongestReason = 120;
    private readonly SortedDictionary<DateOnly, decimal> _closes = [];

    /// <summary>Null while there is more to come.</summary>
    public SourceStockHistory? Result { get; private set; }

    public void Read(string message)
    {
        if (Result is not null || !message.StartsWith('{')) return;
        using var document = JsonDocument.Parse(message);
        if (!document.RootElement.TryGetProperty("m", out var method)) return;
        switch (method.GetString())
        {
            case "timescale_update":
                ReadBars(document.RootElement);
                break;
            case "series_completed":
                Result = _closes.Count > 0 ? new(StockHistoryOutcome.Found, [.. _closes.Select(x => new PricePoint(x.Key, x.Value))]) : Without(StockHistoryOutcome.Unknown, "no days");
                break;
            case "symbol_error":
                Result = Without(StockHistoryOutcome.Unknown, message);
                break;
            case "series_error" or "critical_error" or "protocol_error":
                Result = Without(StockHistoryOutcome.Refused, message);
                break;
        }
    }

    /// <summary>A bar is [time of opening, open, high, low, close, volume].</summary>
    private void ReadBars(JsonElement root)
    {
        if (!root.TryGetProperty("p", out var parts) || parts.ValueKind != JsonValueKind.Array || parts.GetArrayLength() < 2 || parts[1].ValueKind != JsonValueKind.Object) return;
        foreach (var series in parts[1].EnumerateObject())
        {
            if (series.Value.ValueKind != JsonValueKind.Object || !series.Value.TryGetProperty("s", out var bars) || bars.ValueKind != JsonValueKind.Array) continue;
            foreach (var bar in bars.EnumerateArray())
            {
                if (!bar.TryGetProperty("v", out var values) || values.GetArrayLength() < 5 || !values[4].TryGetDecimal(out var close) || close <= 0) continue;
                _closes[CairoTime.DayOf(DateTimeOffset.FromUnixTimeSeconds((long)values[0].GetDouble()).UtcDateTime)] = close;
            }
        }
    }

    private static SourceStockHistory Without(StockHistoryOutcome outcome, string reason) => new(outcome, [], reason[..Math.Min(reason.Length, LongestReason)]);
}
