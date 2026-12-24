using Meezan.Application.Common.Text;
using Meezan.Application.Features.Funds.Common.Dtos;
using Meezan.Application.Features.Funds.Common.Models;
using Meezan.Application.Features.Stocks.Common.Helpers;

namespace Meezan.Application.Features.Funds.Common.Helpers;

public static class FundOrder
{
    /// <summary>The better end first: high returns, low fees. Funds without the number come last.</summary>
    public static IEnumerable<FundCard> By(this IEnumerable<FundCard> funds, FundSort sort)
    {
        var names = SearchText.NameOrder;
        if (sort == FundSort.Name) return funds.OrderBy(f => f.Name, names);
        var known = funds.OrderBy(f => Value(f, sort) is null);
        var ordered = sort == FundSort.Fee ? known.ThenBy(f => Value(f, sort)) : known.ThenByDescending(f => Value(f, sort));
        return ordered.ThenBy(f => f.Name, names);
    }

    public static FundRowDto ToRow(this FundCard fund, FundSort sort = FundSort.ReturnYtd) => new(fund.Code, fund.Name, fund.Logo, Value(fund, sort == FundSort.Name ? FundSort.ReturnYtd : sort));

    public static FundPickDto ToPick(this FundCard fund) => new(fund.Code, fund.Name, fund.Logo, fund.ReturnYtd);

    public static bool Matches(FundCard fund, string normalized) =>
        fund.Code.Contains(normalized, StringComparison.OrdinalIgnoreCase) || SearchText.Normalize(fund.NameAr).Contains(normalized) || SearchText.Normalize(fund.NameEn).Contains(normalized);

    private static decimal? Value(FundCard fund, FundSort sort) => sort switch
    {
        FundSort.ReturnYtd => fund.ReturnYtd,
        FundSort.Fee => fund.Fee,
        _ => null,
    };
}
