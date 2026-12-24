using Meezan.Application.Common.Text;
using Meezan.Application.Features.Funds.Common.Helpers;
using Meezan.Application.Features.Stocks.Common.Dtos;
using Meezan.Application.Features.Stocks.Common.Models;

namespace Meezan.Application.Features.Stocks.Common.Helpers;

public static class StockOrder
{
    /// <summary>Stocks without the number come last whichever way the list runs; equal ones by name.</summary>
    public static IEnumerable<StockCard> By(this IEnumerable<StockCard> stocks, StockSort sort)
    {
        var names = SearchText.NameOrder;
        if (sort == StockSort.Name) return stocks.OrderBy(s => s.Name, names);
        var known = stocks.OrderBy(s => Value(s, sort) is null);
        var ordered = sort is StockSort.Rise or StockSort.Size ? known.ThenByDescending(s => Value(s, sort)) : known.ThenBy(s => Value(s, sort));
        return ordered.ThenBy(s => s.Name, names);
    }

    public static StockRowDto ToRow(this StockCard stock, StockSort sort = StockSort.Name)
    {
        var showsMetric = sort is StockSort.Size or StockSort.FairValue or StockSort.Pe;
        return new(stock.Ticker, stock.Name, stock.Logo, stock.Price, stock.ChangePct, showsMetric ? Value(stock, sort) : null, sort == StockSort.FairValue ? stock.FairMethod : null);
    }

    private static decimal? Value(StockCard stock, StockSort sort) => sort switch
    {
        StockSort.Rise or StockSort.Fall => stock.ChangePct,
        StockSort.Size => stock.MarketCap,
        StockSort.FairValue => stock.GapPct,
        StockSort.Pe => stock.Pe,
        _ => null,
    };
}
