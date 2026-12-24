using Meezan.Domain.Entities.Indices;

namespace Meezan.Application.Common.Interfaces.Repositories;

public interface IIndexRepository
{
    Task<MarketIndex?> GetAsync(string code, CancellationToken cancellationToken = default);
    Task<MarketIndex?> GetWithConstituentsAsync(string code, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MarketIndex>> GetAllAsync(CancellationToken cancellationToken = default);
    void Add(MarketIndex index);
}
