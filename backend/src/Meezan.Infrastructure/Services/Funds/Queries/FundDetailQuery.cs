using Meezan.Application.Common.Interfaces.Queries.Funds;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Domain.Entities;
using Meezan.Infrastructure.Persistence;
using Meezan.Infrastructure.Services.Funds.Classification;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Meezan.Infrastructure.Services.Funds.Queries;

/// <summary>
/// Loads the detail page in parallel across independent DbContexts.
/// The sequential version issued ~7 round-trips to a REMOTE SQL Server
/// (~130 ms each), which pushed the page past its 1 s budget. A DbContext is not
/// thread-safe, so each branch gets its own scope.
/// </summary>
public sealed class FundDetailQuery : IFundDetailQuery
{
    private readonly IServiceScopeFactory _scopeFactory;

    public FundDetailQuery(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    private async Task<T> InScopeAsync<T>(Func<ApplicationDbContext, Task<T>> work, CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return await work(db);
    }

    private async Task<TResult> InScopeRepoAsync<TRepo, TResult>(Func<TRepo, Task<TResult>> work, CancellationToken ct)
        where TRepo : notnull
    {
        using var scope = _scopeFactory.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<TRepo>();
        return await work(repo);
    }

    public async Task<FundDetailBundle?> LoadAsync(int fundId, CancellationToken ct = default)
    {
        var fundTask = InScopeAsync(db => db.Funds.AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == fundId, ct), ct);

        var pricesTask = InScopeRepoAsync<IFundPriceHistoryRepository, List<FundPriceHistory>>(
            repo => repo.GetByFundIdAsync(fundId, ct), ct);

        var analysisTask = InScopeAsync(db => db.FundAnalyses.AsNoTracking()
            .FirstOrDefaultAsync(a => a.FundId == fundId, ct), ct);

        var similarsTask = InScopeRepoAsync<IFundSimilarRepository, List<FundSimilar>>(
            repo => repo.GetByFundIdAsync(fundId, ct), ct);

        var overridesTask = InScopeAsync(db => db.FundCategoryOverrides.AsNoTracking()
            .Where(o => o.FundId == fundId)
            .ToListAsync(ct), ct);

        var categoriesTask = InScopeAsync(db => db.FundCategories.AsNoTracking()
            .Where(c => c.IsVisible && !c.IsDeleted)
            .OrderBy(c => c.DisplayOrder).ThenBy(c => c.NameAr)
            .ToListAsync(ct), ct);

        var typeDefsTask = InScopeAsync(db => db.FundTypeDefinitions.AsNoTracking()
            .Where(t => !t.IsDeleted)
            .ToListAsync(ct), ct);

        await Task.WhenAll(fundTask, pricesTask, analysisTask, similarsTask,
            overridesTask, categoriesTask, typeDefsTask);

        var fund = await fundTask;
        if (fund == null) return null;

        // The fund type override is a single small row; fetch it after the fan-out.
        var typeOverrides = await InScopeAsync(db => db.FundTypeOverrides.AsNoTracking()
            .Where(o => o.FundId == fundId)
            .ToListAsync(ct), ct);

        return new FundDetailBundle
        {
            Fund = fund,
            PriceHistory = await pricesTask,
            Analysis = await analysisTask,
            SimilarFunds = await similarsTask,
            Overrides = await overridesTask,
            Categories = await categoriesTask,
            TypeDefinitions = await typeDefsTask,
            TypeOverrides = typeOverrides
        };
    }

    public async Task<ClassificationContext> LoadContextAsync(CancellationToken ct = default)
    {
        using var scope = _scopeFactory.CreateScope();
        var sp = scope.ServiceProvider;
        var nodeRepo = sp.GetRequiredService<IFundClassificationNodeRepository>();
        var overrideRepo = sp.GetRequiredService<IFundClassificationOverrideRepository>();
        var settingsRepo = sp.GetRequiredService<IFundSyncSettingsRepository>();
        var db = sp.GetRequiredService<Meezan.Infrastructure.Persistence.ApplicationDbContext>();

        var nodes = await nodeRepo.GetAllAsync(true, ct);
        var settings = await settingsRepo.GetAsync(ct);
        var overrides = await db.FundClassificationOverrides.AsNoTracking().ToListAsync(ct);

        var byId = nodes.ToDictionary(n => n.Id);
        var bySlug = nodes.ToDictionary(n => n.Slug, StringComparer.OrdinalIgnoreCase);

        return new ClassificationContext
        {
            Nodes = nodes,
            ById = byId,
            BySlug = bySlug,
            OverridesByFund = overrides.GroupBy(o => o.FundId).ToDictionary(g => g.Key, g => g.ToList()),
            AutoEnabled = settings?.AutoClassificationEnabled ?? true
        };
    }

    public async Task<Dictionary<int, EffectiveClassification>> ResolveEffectiveManyAsync(IEnumerable<Fund> funds, ClassificationContext ctx)
    {
        var dict = new Dictionary<int, EffectiveClassification>();
        foreach (var f in funds) dict[f.Id] = FundClassificationService.ResolveEffective(f, ctx);
        return dict;
    }
}
