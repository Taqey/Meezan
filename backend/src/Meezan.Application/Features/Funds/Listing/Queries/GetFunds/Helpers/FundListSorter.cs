using Meezan.Application.Common.Models.Caching;
using Meezan.Application.Common.Models.Funds;

namespace Meezan.Application.Features.Funds.Listing.Queries.GetFunds.Helpers;

public static class FundListSorter
{
    public static bool IsPriceSort(string? sortField)
        => sortField is "return1m" or "return3m" or "return6m" or "return1y" or "return3y" or "currentprice"
            || string.IsNullOrWhiteSpace(sortField);

    public static List<CachedFundStatic> Sort(
        List<CachedFundStatic> candidates,
        string? sortField,
        bool isDesc,
        Dictionary<int, FundPriceDto> candidatePrices)
    {
        return sortField switch
        {
            "return1m" => isDesc
                ? candidates.OrderByDescending(x => candidatePrices.TryGetValue(x.Id, out var p) ? p.Return1M : null).ToList()
                : candidates.OrderBy(x => candidatePrices.TryGetValue(x.Id, out var p) ? p.Return1M : null).ToList(),
            "return3m" => isDesc
                ? candidates.OrderByDescending(x => candidatePrices.TryGetValue(x.Id, out var p) ? p.Return3M : null).ToList()
                : candidates.OrderBy(x => candidatePrices.TryGetValue(x.Id, out var p) ? p.Return3M : null).ToList(),
            "return6m" => isDesc
                ? candidates.OrderByDescending(x => candidatePrices.TryGetValue(x.Id, out var p) ? p.Return6M : null).ToList()
                : candidates.OrderBy(x => candidatePrices.TryGetValue(x.Id, out var p) ? p.Return6M : null).ToList(),
            "return3y" => isDesc
                ? candidates.OrderByDescending(x => candidatePrices.TryGetValue(x.Id, out var p) ? p.Return3Y : null).ToList()
                : candidates.OrderBy(x => candidatePrices.TryGetValue(x.Id, out var p) ? p.Return3Y : null).ToList(),
            "aum" => isDesc
                ? candidates.OrderByDescending(x => x.Aum).ToList()
                : candidates.OrderBy(x => x.Aum).ToList(),
            "managementfee" => isDesc
                ? candidates.OrderByDescending(x => x.ManagementFee).ToList()
                : candidates.OrderBy(x => x.ManagementFee).ToList(),
            "totalscore" => isDesc
                ? candidates.OrderByDescending(x => x.TotalScore).ToList()
                : candidates.OrderBy(x => x.TotalScore).ToList(),
            "name" => isDesc
                ? candidates.OrderByDescending(x => x.NameAr).ToList()
                : candidates.OrderBy(x => x.NameAr).ToList(),
            "currentprice" => isDesc
                ? candidates.OrderByDescending(x => candidatePrices.TryGetValue(x.Id, out var p) ? p.CurrentPrice : null).ToList()
                : candidates.OrderBy(x => candidatePrices.TryGetValue(x.Id, out var p) ? p.CurrentPrice : null).ToList(),
            _ => isDesc
                ? candidates.OrderByDescending(x => candidatePrices.TryGetValue(x.Id, out var p) ? p.Return1Y : null).ToList()
                : candidates.OrderBy(x => candidatePrices.TryGetValue(x.Id, out var p) ? p.Return1Y : null).ToList()
        };
    }
}
