using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Sql.Repositories;

internal sealed class FavouriteRepository(MeezanDbContext context) : IFavouriteRepository
{
    public Task<Favourite?> GetStockAsync(string userId, int stockId, CancellationToken cancellationToken = default) =>
        context.Favourites.SingleOrDefaultAsync(x => x.UserId == userId && x.StockId == stockId, cancellationToken);

    public Task<Favourite?> GetFundAsync(string userId, int fundId, CancellationToken cancellationToken = default) =>
        context.Favourites.SingleOrDefaultAsync(x => x.UserId == userId && x.FundId == fundId, cancellationToken);

    public void Add(Favourite favourite) => context.Add(favourite);

    public void Remove(Favourite favourite) => context.Remove(favourite);
}
