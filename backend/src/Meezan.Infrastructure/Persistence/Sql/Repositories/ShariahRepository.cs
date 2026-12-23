using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Domain.Market;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Sql.Repositories;

internal sealed class ShariahRepository(MeezanDbContext context) : IShariahRepository
{
    public Task<ShariahVerdict?> GetVerdictAsync(int stockId, CancellationToken cancellationToken = default) =>
        context.ShariahVerdicts.SingleOrDefaultAsync(x => x.StockId == stockId, cancellationToken);

    public async Task<IReadOnlyList<ShariahOpinion>> GetOpinionsAsync(int stockId, CancellationToken cancellationToken = default) =>
        await context.ShariahOpinions.Where(x => x.StockId == stockId).ToListAsync(cancellationToken);

    public void Add(ShariahVerdict verdict) => context.Add(verdict);

    public void Add(ShariahOpinion opinion) => context.Add(opinion);

    public void Remove(ShariahOpinion opinion) => context.Remove(opinion);
}
