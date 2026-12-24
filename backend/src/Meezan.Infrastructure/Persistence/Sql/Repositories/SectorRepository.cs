using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Domain.Entities.Stocks;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Sql.Repositories;

internal sealed class SectorRepository(MeezanDbContext context) : ISectorRepository
{
    public Task<Sector?> GetAsync(int id, CancellationToken cancellationToken = default) =>
        context.Sectors.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<Sector?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default) =>
        context.Sectors.SingleOrDefaultAsync(x => x.Slug == slug, cancellationToken);

    public async Task<IReadOnlyList<Sector>> GetAllAsync(CancellationToken cancellationToken = default) => await context.Sectors.ToListAsync(cancellationToken);

    public void Add(Sector sector) => context.Add(sector);
}
