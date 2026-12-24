using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Domain.Entities.Funds;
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

    public Task<List<Fund>> GetByCodesAsync(IReadOnlyCollection<string> codes, CancellationToken cancellationToken = default) =>
        context.Funds.Include(x => x.Category).Where(x => codes.Contains(x.Code)).ToListAsync(cancellationToken);

    public Task<List<Fund>> GetByCategoryAsync(int categoryId, CancellationToken cancellationToken = default) =>
        context.Funds.Include(x => x.Category).Where(x => x.Category!.FundCategoryId == categoryId).ToListAsync(cancellationToken);

    public Task<List<Fund>> GetByManagerAsync(int managerId, CancellationToken cancellationToken = default) =>
        context.Funds.Where(x => x.AssetManagerId == managerId).ToListAsync(cancellationToken);

    public Task<List<Fund>> GetManyWithNumbersAsync(IReadOnlyCollection<string>? codes, CancellationToken cancellationToken = default) =>
        context.Funds.Include(x => x.Category).Include(x => x.Performance).Where(x => codes == null || codes.Contains(x.Code)).OrderBy(x => x.Code).ToListAsync(cancellationToken);

    public Task<List<string>> GetAllCodesAsync(CancellationToken cancellationToken = default) => context.Funds.Select(x => x.Code).ToListAsync(cancellationToken);

    public Task<List<Fund>> GetAllWithManagersAsync(CancellationToken cancellationToken = default) => context.Funds.Include(x => x.AssetManager).Include(x => x.Category).ToListAsync(cancellationToken);

    public Task<List<FundCategory>> GetCategoriesAsync(CancellationToken cancellationToken = default) => context.FundCategories.ToListAsync(cancellationToken);

    public Task<List<AssetManager>> GetManagersAsync(CancellationToken cancellationToken = default) => context.AssetManagers.ToListAsync(cancellationToken);

    public Task<FundCategory?> GetCategoryAsync(string slug, CancellationToken cancellationToken = default) =>
        context.FundCategories.SingleOrDefaultAsync(x => x.Slug == slug, cancellationToken);

    public Task<AssetManager?> GetManagerAsync(string code, CancellationToken cancellationToken = default) =>
        context.AssetManagers.SingleOrDefaultAsync(x => x.Code == code, cancellationToken);

    public void Add(Fund fund) => context.Add(fund);

    public void Add(FundCategory category) => context.Add(category);

    public void Add(AssetManager manager) => context.Add(manager);

    public void Remove(FundCategory category) => context.Remove(category);
}
