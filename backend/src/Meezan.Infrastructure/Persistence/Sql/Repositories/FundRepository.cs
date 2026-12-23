using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Domain.Market;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Sql.Repositories;

internal sealed class FundRepository(MeezanDbContext context) : IFundRepository
{
    public Task<int?> FindIdAsync(string code, CancellationToken cancellationToken = default) =>
        context.Funds.Where(x => x.Code == code).Select(x => (int?)x.Id).SingleOrDefaultAsync(cancellationToken);

    public Task<Fund?> GetAsync(string code, CancellationToken cancellationToken = default) =>
        context.Funds.Include(x => x.Category).SingleOrDefaultAsync(x => x.Code == code, cancellationToken);

    public Task<Fund?> GetWithPerformanceAsync(string code, CancellationToken cancellationToken = default) =>
        context.Funds.Include(x => x.Performance).SingleOrDefaultAsync(x => x.Code == code, cancellationToken);

    public Task<FundCategory?> GetCategoryAsync(string slug, CancellationToken cancellationToken = default) =>
        context.FundCategories.SingleOrDefaultAsync(x => x.Slug == slug, cancellationToken);

    public Task<AssetManager?> GetManagerAsync(string code, CancellationToken cancellationToken = default) =>
        context.AssetManagers.SingleOrDefaultAsync(x => x.Code == code, cancellationToken);

    public void Add(Fund fund) => context.Add(fund);

    public void Add(FundCategory category) => context.Add(category);

    public void Add(AssetManager manager) => context.Add(manager);
}
