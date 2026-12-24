using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Domain.Entities.Indices;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Sql.Repositories;

internal sealed class IndexRepository(MeezanDbContext context) : IIndexRepository
{
    public Task<MarketIndex?> GetAsync(string code, CancellationToken cancellationToken = default) =>
        context.Indices.SingleOrDefaultAsync(x => x.Code == code, cancellationToken);

    public Task<MarketIndex?> GetWithConstituentsAsync(string code, CancellationToken cancellationToken = default) =>
        context.Indices.Include(x => x.Constituents).SingleOrDefaultAsync(x => x.Code == code, cancellationToken);

    public async Task<IReadOnlyList<MarketIndex>> GetAllAsync(CancellationToken cancellationToken = default) => await context.Indices.OrderBy(x => x.Id).ToListAsync(cancellationToken);

    public void Add(MarketIndex index) => context.Add(index);
}
