using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Domain.Entities.Shariah;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Sql.Repositories;

internal sealed class ShariahRepository(MeezanDbContext context) : IShariahRepository
{
    public Task<ShariahVerdict?> GetVerdictAsync(int stockId, CancellationToken cancellationToken = default) =>
        context.ShariahVerdicts.SingleOrDefaultAsync(x => x.StockId == stockId, cancellationToken);

    public async Task<IReadOnlyList<ShariahOpinion>> GetOpinionsAsync(int stockId, CancellationToken cancellationToken = default) =>
        await context.ShariahOpinions.Where(x => x.StockId == stockId).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ShariahVerdict>> GetEveryVerdictAsync(CancellationToken cancellationToken = default) => await context.ShariahVerdicts.ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ShariahOpinion>> GetEveryOpinionAsync(CancellationToken cancellationToken = default) => await context.ShariahOpinions.ToListAsync(cancellationToken);

    public void Add(ShariahVerdict verdict) => context.Add(verdict);

    public void Add(ShariahOpinion opinion) => context.Add(opinion);

    public void Remove(ShariahOpinion opinion) => context.Remove(opinion);
}
