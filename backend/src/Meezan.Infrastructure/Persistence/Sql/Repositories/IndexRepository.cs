using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Domain.Market;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Sql.Repositories;

internal sealed class IndexRepository(MeezanDbContext context) : IIndexRepository
{
    public Task<MarketIndex?> GetAsync(string code, CancellationToken cancellationToken = default) =>
        context.Indices.SingleOrDefaultAsync(x => x.Code == code, cancellationToken);

    public Task<MarketIndex?> GetWithConstituentsAsync(string code, CancellationToken cancellationToken = default) =>
        context.Indices.Include(x => x.Constituents).SingleOrDefaultAsync(x => x.Code == code, cancellationToken);

    public void Add(MarketIndex index) => context.Add(index);
}
