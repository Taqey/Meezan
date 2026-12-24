using Meezan.Infrastructure.DataSources.Catalog;
using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Infrastructure.DataSources.Stocks.Quotes.Bulk;

namespace Meezan.Infrastructure.DataSources.Indices.Values;

/// <summary>Index values: four in one scan, two over the socket.</summary>
internal sealed class IndexValueSource(MarketScanClient scanner, IIndexValueSocket socket) : IIndexValueSource
{
    private const string Source = DataProviders.MarketScan.Name;
    private static readonly Dictionary<string, string> Scanned = new() { ["EGX30"] = "EGX30", ["EGX70"] = "EGX70EWI", ["EGX100"] = "EGX100EWI", ["TAMAYUZ"] = "TAMAYUZ" };
    private static readonly Dictionary<string, string> Streamed = new() { ["EGX33"] = "EGX:SHARIAH", ["EGX35-LV"] = "EGX:EGX35-LV" };

    public async Task<IReadOnlyList<SourceIndexValue>> GetAsync(IReadOnlyCollection<string> codes, CancellationToken cancellationToken = default)
    {
        var values = new List<SourceIndexValue>();
        var rows = (await scanner.GetSymbolsAsync(Scanned.Values.Select(x => $"EGX:{x}"), cancellationToken)).DistinctBy(x => x.Ticker).ToDictionary(x => x.Ticker);
        foreach (var code in codes)
        {
            if (Scanned.TryGetValue(code, out var name) && rows.GetValueOrDefault(name) is { Close: > 0 } row) values.Add(new(code, Rounded(row.Close.Value), Rounded(row.ChangePct), Source));
            if (Streamed.TryGetValue(code, out var symbol) && await socket.GetAsync(symbol, cancellationToken) is { Value: > 0 } quote) values.Add(new(code, Rounded(quote.Value.Value), Rounded(quote.ChangePct), Source, quote.TradedAt));
        }

        return values;
    }

    private static decimal Rounded(decimal value) => decimal.Round(value, 2);

    private static decimal? Rounded(decimal? value) => value is { } known ? Rounded(known) : null;
}
