using Meezan.Domain.App;

namespace Meezan.Application.Common.Interfaces.Persistence.V1;

public interface IFavouriteRepository
{
    Task<Favourite?> GetStockAsync(string userId, int stockId, CancellationToken cancellationToken = default);
    Task<Favourite?> GetFundAsync(string userId, int fundId, CancellationToken cancellationToken = default);
    void Add(Favourite favourite);
    void Remove(Favourite favourite);
}
