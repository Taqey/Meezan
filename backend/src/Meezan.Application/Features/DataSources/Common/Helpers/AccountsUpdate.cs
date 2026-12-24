using Meezan.Application.Common.Admin;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Domain.Entities.Stocks;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

public static class AccountsUpdate
{
    /// <summary>A number the page does not show keeps its last value.</summary>
    public static void Apply(Stock stock, SourceAccounts accounts, DateOnly today, DateTime now)
    {
        var numbers = stock.Fundamentals ??= new StockFundamentals { Source = accounts.Source };
        (numbers.Eps, numbers.Bvps) = (accounts.Eps ?? numbers.Eps, accounts.Bvps ?? numbers.Bvps);
        (numbers.SharesOutstanding, numbers.NominalValue) = (accounts.SharesOutstanding ?? numbers.SharesOutstanding, accounts.NominalValue ?? numbers.NominalValue);
        (numbers.Source, numbers.AsOf) = (accounts.Source, today);
        StockNumbers.Revalue(stock, now);
    }
}
