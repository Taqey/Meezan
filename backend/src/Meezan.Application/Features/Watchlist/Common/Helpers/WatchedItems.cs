using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Features.Watchlist.Common.Dtos;

namespace Meezan.Application.Features.Watchlist.Common.Helpers;

public static class WatchedItems
{
    /// <summary>The id of a stock or a fund, or null when there is none with this code.</summary>
    public static Task<int?> FindAsync(IUnitOfWork work, FavouriteKind kind, string code, CancellationToken cancellationToken) =>
        kind == FavouriteKind.Stock ? work.Stocks.FindIdAsync(code, cancellationToken) : work.Funds.FindIdAsync(code, cancellationToken);
}
