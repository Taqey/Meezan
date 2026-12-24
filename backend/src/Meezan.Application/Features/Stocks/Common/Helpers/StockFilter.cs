using Meezan.Application.Common.Text;
using Meezan.Application.Features.Stocks.Common.Dtos;
using Meezan.Application.Features.Stocks.Common.Models;
using Meezan.Domain.Enums.Shariah;

namespace Meezan.Application.Features.Stocks.Common.Helpers;

/// <summary>The filters of the stock list. Each one can be left out, so a facet counts what choosing it would give.</summary>
public static class StockFilter
{
    private const decimal Large = 10_000_000_000;
    private const decimal Medium = 1_000_000_000;

    public static SizeBand? SizeOf(StockCard stock) => stock.MarketCap switch
    {
        null or 0 => null,
        >= Large => SizeBand.Large,
        >= Medium => SizeBand.Medium,
        _ => SizeBand.Small,
    };

    public static FairFilter? FairOf(StockCard stock) => stock.GapPct switch { null => null, < 0 => FairFilter.Below, _ => FairFilter.Above };

    public static ProfitFilter? ProfitOf(StockCard stock) => stock.Eps switch { null => null, > 0 => ProfitFilter.Profit, _ => ProfitFilter.Loss };

    /// <summary>Codes are stored without spaces; people and old links write EGX 33.</summary>
    public static string IndexCode(string code) => code.Replace(" ", "").ToUpperInvariant();

    public static IEnumerable<StockCard> Apply(IEnumerable<StockCard> stocks, StockQuery query)
    {
        var text = SearchText.Normalize(query.Q ?? "");
        var index = query.Index is null ? null : IndexCode(query.Index);
        return stocks.Where(s =>
            (text.Length == 0 || Matches(s, text))
            && (query.Shariah != true || s.Shariah == ShariahState.Compliant)
            && (query.SectorId is not { Count: > 0 } || (s.SectorId is { } sector && query.SectorId.Contains(sector)))
            && (index is null || s.Indices.Contains(index))
            && (query.Size is not { Count: > 0 } || (SizeOf(s) is { } size && query.Size.Contains(size)))
            && (query.Fair is null || FairOf(s) == query.Fair)
            && (query.Profit is null || ProfitOf(s) == query.Profit));
    }

    public static bool Matches(StockCard stock, string normalized) =>
        stock.Ticker.Contains(normalized, StringComparison.OrdinalIgnoreCase) || SearchText.Normalize(stock.NameAr).Contains(normalized) || SearchText.Normalize(stock.NameEn).Contains(normalized);
}
