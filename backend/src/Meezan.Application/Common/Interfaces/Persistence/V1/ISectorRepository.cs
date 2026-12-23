using Meezan.Domain.Market;

namespace Meezan.Application.Common.Interfaces.Persistence.V1;

public interface ISectorRepository
{
    Task<Sector?> GetAsync(int id, CancellationToken cancellationToken = default);
    Task<Sector?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Sector>> GetAllAsync(CancellationToken cancellationToken = default);
    void Add(Sector sector);
}
