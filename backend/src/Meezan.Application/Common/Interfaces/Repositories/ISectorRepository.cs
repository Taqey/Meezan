using Meezan.Domain.Entities.Stocks;

namespace Meezan.Application.Common.Interfaces.Repositories;

public interface ISectorRepository
{
    Task<Sector?> GetAsync(int id, CancellationToken cancellationToken = default);
    Task<Sector?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Sector>> GetAllAsync(CancellationToken cancellationToken = default);
    void Add(Sector sector);
}
