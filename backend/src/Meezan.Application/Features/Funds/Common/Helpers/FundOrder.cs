using Meezan.Application.Common.Text;
using Meezan.Application.Features.Funds.Common.Dtos;
using Meezan.Application.Features.Funds.Common.Models;
using Meezan.Application.Features.Stocks.Common.Helpers;

namespace Meezan.Application.Features.Funds.Common.Helpers;

public static class FundOrder
{
    /// <summary>The better end first: high returns, small falls, low fees. Funds without the number come last.</summary>
    public static IEnumerable<FundCard> By(this IEnumerable<FundCard> funds, FundSort sort)
    {
        var names = SearchText.NameOrder;
        if (sort == FundSort.Name) return funds.OrderBy(f => f.Name, names);
        var known = funds.OrderBy(f => Value(f, sort) is null);
        var ordered = sort is FundSort.Drawdown or FundSort.Fee ? known.ThenBy(f => Value(f, sort)) : known.ThenByDescending(f => Value(f, sort));
        return ordered.ThenBy(f => f.Name, names);
    }

    public static FundRowDto ToRow(this FundCard fund, FundSort sort = FundSort.Return1Y) => new(fund.Code, fund.Name, fund.Logo, Value(fund, sort == FundSort.Name ? FundSort.Return1Y : sort));

    public static FundPickDto ToPick(this FundCard fund) => new(fund.Code, fund.Name, fund.Logo, fund.Return1Y);

    public static bool Matches(FundCard fund, string normalized) =>
        fund.Code.Contains(normalized, StringComparison.OrdinalIgnoreCase) || SearchText.Normalize(fund.NameAr).Contains(normalized) || SearchText.Normalize(fund.NameEn).Contains(normalized);

    private static decimal? Value(FundCard fund, FundSort sort) => sort switch
    {
        FundSort.Return1Y => fund.Return1Y,
        FundSort.Return3Y => fund.Return3Y,
        FundSort.Drawdown => fund.MaxDrawdown,
        FundSort.Fee => fund.Fee,
        FundSort.Size => fund.Size,
        _ => null,
    };
}
