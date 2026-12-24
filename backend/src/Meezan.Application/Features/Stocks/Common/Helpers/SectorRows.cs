using Meezan.Application.Features.Market.Common.Helpers;
using Meezan.Application.Features.Stocks.Common.Dtos;
using Meezan.Application.Features.Stocks.Common.Models;

namespace Meezan.Application.Features.Stocks.Common.Helpers;

public static class SectorRows
{
    /// <summary>Largest first, by number of stocks.</summary>
    public static IReadOnlyList<SectorRowDto> WithNumbers(IReadOnlyList<SectorRowDto> sectors, IEnumerable<StockCard> stocks)
    {
        var bySector = stocks.Where(s => s.SectorId is not null).ToLookup(s => s.SectorId!.Value);
        return [.. sectors
            .Select(s => s with { Stocks = bySector[s.Id].Count(), ChangePct = MarketMath.WeightedChange([.. bySector[s.Id]]) })
            .Where(s => s.Stocks > 0)
            .OrderByDescending(s => s.Stocks)];
    }
}
