using Meezan.Application.Common.Text;
using Meezan.Application.Features.Indices.Common.Models;
using Meezan.Domain.Entities.Stocks;

namespace Meezan.Application.Features.Indices.Common.Helpers;

/// <summary>Finds the stock of every row: by ticker, then by Arabic name. A row with a ticker and a name we do not know is a new listing.</summary>
public sealed record IndexFileMatch(IReadOnlyList<IndexMemberMatch> Members, IReadOnlyList<Stock> NewStocks, IReadOnlyList<string> Skipped)
{
    private const int LongestTicker = 16;

    public static IndexFileMatch Match(IReadOnlyList<IndexFileRow> rows, IReadOnlyList<Stock> stocks, IReadOnlyList<Sector> sectors)
    {
        var byTicker = stocks.ToDictionary(x => x.Ticker, StringComparer.OrdinalIgnoreCase);
        var byName = stocks.SelectMany(x => new[] { x.OfficialNameAr, x.DisplayName }.Select(name => (Key: ArabicTextNormalizer.Normalize(name), Stock: x)))
            .Where(x => x.Key.Length > 0).DistinctBy(x => x.Key).ToDictionary(x => x.Key, x => x.Stock);
        var (members, added, skipped) = (new Dictionary<Stock, decimal?>(), new List<Stock>(), new List<string>());

        foreach (var row in rows)
        {
            var stock = Find(row);
            if (stock is null && IsListing(row))
            {
                stock = new Stock { Ticker = row.Ticker!.ToUpperInvariant(), OfficialNameAr = row.NameAr!.Trim(), OfficialNameEn = row.NameEn };
                byTicker[stock.Ticker] = stock;
                added.Add(stock);
            }

            if (stock is null)
            {
                skipped.Add($"{row.Row}: {row.Ticker ?? row.NameAr ?? row.NameEn}");
                continue;
            }

            // Only an empty sector is filled; one chosen in the admin stays.
            stock.SectorId ??= FindSector(sectors, row)?.Id;
            members[stock] = row.WeightPct;
        }

        return new([.. members.Select(x => new IndexMemberMatch(x.Key, x.Value))], added, skipped);

        Stock? Find(IndexFileRow row) =>
            row.Ticker is { Length: > 0 } ticker && byTicker.TryGetValue(ticker, out var known) ? known
            : byName.GetValueOrDefault(ArabicTextNormalizer.Normalize(row.NameAr));
    }

    private static bool IsListing(IndexFileRow row) => row.Ticker is { Length: > 1 and <= LongestTicker } ticker && ticker.All(char.IsAsciiLetterOrDigit) && !string.IsNullOrWhiteSpace(row.NameAr);

    private static Sector? FindSector(IReadOnlyList<Sector> sectors, IndexFileRow row)
    {
        var arabic = ArabicTextNormalizer.Normalize(row.SectorAr);
        return sectors.FirstOrDefault(x => string.Equals(x.NameEn, row.SectorEn?.Trim(), StringComparison.OrdinalIgnoreCase) || (arabic.Length > 0 && ArabicTextNormalizer.Normalize(x.NameAr) == arabic));
    }
}
