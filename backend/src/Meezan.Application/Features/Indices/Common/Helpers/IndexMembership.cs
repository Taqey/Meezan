using Meezan.Application.Common.Admin;
using Meezan.Application.Features.Indices.Common.Dtos;
using Meezan.Domain.Entities.Indices;
using Meezan.Domain.Entities.Stocks;

namespace Meezan.Application.Features.Indices.Common.Helpers;

public static class IndexMembership
{
    /// <summary>Makes the members exactly those of the file. New stocks must be saved first, for their ids.</summary>
    public static IndexImportDto Replace(MarketIndex index, IndexFileMatch match)
    {
        var wanted = match.Members.ToDictionary(x => x.Stock.Id, x => x.WeightPct);
        var removed = index.Constituents.RemoveAll(x => !wanted.ContainsKey(x.StockId));
        var known = index.Constituents.ToDictionary(x => x.StockId);
        foreach (var (stockId, weight) in wanted)
        {
            if (!known.TryGetValue(stockId, out var member)) index.Constituents.Add(member = new IndexConstituent { StockId = stockId });
            member.WeightPct = weight is > 0 and <= 100 ? weight : null;
        }

        var weights = index.Constituents.Where(x => x.WeightPct is not null).ToList();
        return new(wanted.Count, wanted.Count - known.Count, removed, [.. match.NewStocks.Select(x => x.Ticker)], weights.Count == 0 ? null : weights.Sum(x => x.WeightPct), [.. match.Skipped.Take(AdminRules.MaxTickers)]);
    }
}
