using Meezan.Application.Common.Interfaces.Queries.Funds;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Caching;
using Meezan.Application.Features.Funds.Classification.Dtos;
using Meezan.Application.Features.Funds.Listing.Dtos;
using Meezan.Application.Features.Funds.Types.Dtos;
using Meezan.Domain.Entities;
using Meezan.Domain.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Caching;

/// <summary>
/// Builds and caches the fund classification tree, effective classifications, and fund type options.
/// </summary>
public sealed class FundClassificationCache : IFundClassificationCache
{
    private static readonly TimeSpan L1Ttl = TimeSpan.FromMinutes(10);

    private readonly IServiceScopeFactory _scopes;
    private readonly IFundCacheStateStore _state;
    private readonly ILogger<FundClassificationCache> _logger;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public FundClassificationCache(
        IServiceScopeFactory scopes,
        IFundCacheStateStore state,
        ILogger<FundClassificationCache> logger)
    {
        _scopes = scopes;
        _state = state;
        _logger = logger;
    }

    public async Task<CachedClassificationDataset> GetAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var ver = await _state.GetDatasetVersionAsync("catalog", ct);
        var key = _state.BuildVersionedKey("classification", ver);

        var cached = await _state.GetAsync<CachedClassificationDataset>(key, ct);
        if (cached != null)
        {
            _state.RecordL1Hit();
            return cached;
        }

        _state.RecordL1Miss();
        _state.RecordL2Miss();

        await _lock.WaitAsync(ct);
        try
        {
            var recheck = await _state.GetAsync<CachedClassificationDataset>(key, ct);
            if (recheck != null) return recheck;

            var rebuilt = await RebuildAsync(ct);
            if (rebuilt == null || ct.IsCancellationRequested)
            {
                _logger.LogWarning("Classification dataset build yielded empty or cancelled results. Nothing stored in cache.");
                return rebuilt ?? new CachedClassificationDataset();
            }

            await _state.SetAsync(key, rebuilt, L1Ttl, ct);
            _state.RecordRebuild();
            return rebuilt;
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<CachedClassificationDataset> RebuildAsync(CancellationToken ct)
    {
        using var scope = _scopes.CreateScope();
        var nodeRepo = scope.ServiceProvider.GetRequiredService<IFundClassificationNodeRepository>();
        var fundRepo = scope.ServiceProvider.GetRequiredService<IFundRepository>();
        var typeDefRepo = scope.ServiceProvider.GetRequiredService<IFundTypeDefinitionRepository>();
        var typeOverrideRepo = scope.ServiceProvider.GetRequiredService<IFundTypeOverrideRepository>();
        var detailQuery = scope.ServiceProvider.GetRequiredService<IFundDetailQuery>();

        var allNodes = await nodeRepo.GetAllAsync(false, ct);
        var visibleNodes = allNodes.Where(n => n.IsVisible && !n.IsDeleted).ToList();
        var allFunds = await fundRepo.GetAllStaticAsync(ct);
        var activeFunds = allFunds.Where(f => f.IsActive).ToList();

        var ctx = await detailQuery.LoadContextAsync(ct);

        var effectiveMap = new Dictionary<int, EffectiveClassificationDto>();
        foreach (var fund in activeFunds)
        {
            var eff = Meezan.Infrastructure.Funds.Classification.FundClassificationService.ResolveEffective(fund, ctx);
            if (eff?.NodeId != null && ctx.ById.TryGetValue(eff.NodeId.Value, out FundClassificationNode? mNode) && mNode != null)
            {
                var pathNodes = FundClassificationTreeEngine.BuildPath(mNode, ctx.ById);
                var root = pathNodes.FirstOrDefault();
                var leaf = pathNodes.LastOrDefault();

                effectiveMap[fund.Id] = new EffectiveClassificationDto
                {
                    NodeId = eff.NodeId,
                    Slug = eff.Slug,
                    NameAr = mNode.NameAr,
                    NameEn = mNode.NameEn,
                    Path = string.Join(" > ", pathNodes.Select(p => p.NameAr)),
                    RootSlug = root?.Slug ?? eff.Slug,
                    RootNameAr = root?.NameAr ?? mNode.NameAr,
                    RootNameEn = root?.NameEn ?? mNode.NameEn,
                    LeafSlug = leaf?.Slug ?? eff.Slug,
                    LeafNameAr = leaf?.NameAr ?? mNode.NameAr,
                    LeafNameEn = leaf?.NameEn ?? mNode.NameEn,
                    Source = eff.Source,
                    PathSlugs = pathNodes.Select(p => p.Slug).ToList(),
                    PathNamesAr = pathNodes.Select(p => p.NameAr).ToList(),
                    PathNamesEn = pathNodes.Select(p => p.NameEn).ToList()
                };
            }
        }

        var descendantFundsMap = new Dictionary<int, HashSet<int>>();
        foreach (var node in visibleNodes)
        {
            var descNodeIds = FundClassificationTreeEngine.DescendantIds(allNodes, node.Id);
            descNodeIds.Add(node.Id);
            var fundIds = new HashSet<int>();
            foreach (var (fId, effDto) in effectiveMap)
            {
                if (effDto.NodeId.HasValue && descNodeIds.Contains(effDto.NodeId.Value))
                {
                    fundIds.Add(fId);
                }
            }
            descendantFundsMap[node.Id] = fundIds;
        }

        var byId = allNodes.ToDictionary(n => n.Id);
        var tree = visibleNodes.Select(n => new FundClassificationTreeDto
        {
            Id = n.Id,
            Slug = n.Slug,
            NameAr = n.NameAr,
            NameEn = n.NameEn,
            Level = n.Level,
            ParentSlug = n.ParentId.HasValue && byId.TryGetValue(n.ParentId.Value, out var p) ? p.Slug : null,
            DisplayOrder = n.DisplayOrder,
            ChildrenLabelAr = n.ChildrenLabelAr,
            ChildrenLabelEn = n.ChildrenLabelEn,
            DirectFundCount = effectiveMap.Values.Count(e => e.NodeId == n.Id),
            TotalFundCount = descendantFundsMap.TryGetValue(n.Id, out var s) ? s.Count : 0,
            HasAutoRule = !string.IsNullOrWhiteSpace(n.AutoRuleJson)
        }).Where(t => t.TotalFundCount > 0).ToList();

        var allDefs = await typeDefRepo.GetAllAsync(false, ct);
        var defsBySlug = allDefs.ToDictionary(d => d.Slug, d => new CachedTypeDefinition
        {
            Id = d.Id,
            Slug = d.Slug,
            NameAr = d.NameAr,
            NameEn = d.NameEn,
            DisplayOrder = d.DisplayOrder,
            IsVisible = d.IsVisible,
            IsDeleted = d.IsDeleted
        });

        var typeOptions = allDefs
            .Where(t => t.IsVisible && !t.IsDeleted)
            .OrderBy(t => t.DisplayOrder)
            .ThenBy(t => t.NameAr)
            .Select(t => new FundTypeOptionDto
            {
                Id = t.Id,
                Slug = t.Slug,
                NameAr = t.NameAr,
                NameEn = t.NameEn,
                DisplayOrder = t.DisplayOrder
            }).ToList();

        var overrides = await typeOverrideRepo.GetAllFundOverridesAsync(ct);
        var typeOverrides = overrides.ToDictionary(
            kv => kv.Key,
            kv => (kv.Value, defsBySlug.Values.FirstOrDefault(d => d.Id == kv.Value)?.Slug ?? string.Empty));

        var totalCount = activeFunds.Count;
        var islamicCount = activeFunds.Count(f => f.IsIslamic);
        var totalAum = (double)activeFunds.Sum(f => f.Aum ?? 0);
        var bestFund = activeFunds.Where(f => f.DailyChange != null).OrderByDescending(f => f.DailyChange).FirstOrDefault();

        var assetManagers = activeFunds
            .Where(f => f.AssetManagerId.HasValue && !string.IsNullOrWhiteSpace(f.AssetManagerName))
            .GroupBy(f => new { Id = f.AssetManagerId!.Value, NameAr = f.AssetManagerName, NameEn = f.AssetManagerNameEn })
            .Select(g => new FundAssetManagerOptionDto
            {
                Id = g.Key.Id,
                NameAr = g.Key.NameAr,
                NameEn = g.Key.NameEn,
                FundCount = g.Count()
            })
            .OrderByDescending(m => m.FundCount)
            .ThenBy(m => m.NameAr)
            .ToList();

        return new CachedClassificationDataset
        {
            Tree = tree,
            EffectiveByFundId = effectiveMap,
            NodeDescendantFundIds = descendantFundsMap,
            SlugToNodeId = visibleNodes.ToDictionary(n => n.Slug, n => n.Id, StringComparer.OrdinalIgnoreCase),
            TypeOptions = typeOptions,
            TypeDefsBySlug = defsBySlug,
            TypeOverrides = typeOverrides,
            AssetManagers = assetManagers,
            Stats = new FundStatsDto
            {
                TotalCount = totalCount,
                IslamicCount = islamicCount,
                TotalAum = totalAum,
                BestDailyChange = bestFund != null ? (double?)bestFund.DailyChange : null,
                BestDailyChangeCode = bestFund?.Code
            }
        };
    }
}
