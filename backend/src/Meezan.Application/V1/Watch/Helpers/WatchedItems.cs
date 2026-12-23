using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Watch.Helpers;

public static class WatchedItems
{
    /// <summary>The id of a stock or a fund, or null when there is none with this code.</summary>
    public static Task<int?> FindAsync(IUnitOfWork work, FavouriteKind kind, string code, CancellationToken cancellationToken) =>
        kind == FavouriteKind.Stock ? work.Stocks.FindIdAsync(code, cancellationToken) : work.Funds.FindIdAsync(code, cancellationToken);
}
