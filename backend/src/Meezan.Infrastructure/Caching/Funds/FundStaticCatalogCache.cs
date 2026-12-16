using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Caching;
using Meezan.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Caching;

/// <summary>
/// Builds and caches static fund metadata, analyses, similar links, and category overrides.
/// </summary>
public sealed class FundStaticCatalogCache : IFundStaticCatalogCache
{
    private static readonly TimeSpan L1Ttl = TimeSpan.FromMinutes(10);

    private readonly IServiceScopeFactory _scopes;
    private readonly IFundCacheStateStore _state;
    private readonly IFundClassificationCache _classificationCache;
    private readonly ILogger<FundStaticCatalogCache> _logger;
    private readonly SemaphoreSlim _lock = new(1, 1);

    private DateTime? _cooldownUntilUtc;
    private int _isRebuilding;

    public FundStaticCatalogCache(
        IServiceScopeFactory scopes,
        IFundCacheStateStore state,
        IFundClassificationCache classificationCache,
        ILogger<FundStaticCatalogCache> logger)
    {
        _scopes = scopes;
        _state = state;
        _classificationCache = classificationCache;
        _logger = logger;
    }

    public async Task<Dictionary<int, CachedFundStatic>> GetAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var ver = await _state.GetDatasetVersionAsync("catalog", ct);
        var key = _state.BuildVersionedKey("static_funds", ver);

        var cached = await _state.GetAsync<Dictionary<int, CachedFundStatic>>(key, ct);
        if (cached != null && cached.Count > 0)
        {
            _state.RecordL1Hit();
            return cached;
        }

        if (cached != null)
        {
            await _state.RemoveAsync(key, ct);
        }

        _state.RecordL1Miss();
        _state.RecordL2Miss();

        if (_cooldownUntilUtc.HasValue && DateTime.UtcNow < _cooldownUntilUtc.Value)
        {
            _logger.LogWarning("Fund static cache build cooldown active until {CooldownUntil}. Falling back to direct query.", _cooldownUntilUtc.Value);
            return await RebuildAsync(ct);
        }

        await _lock.WaitAsync(ct);
        try
        {
            var recheck = await _state.GetAsync<Dictionary<int, CachedFundStatic>>(key, ct);
            if (recheck != null && recheck.Count > 0) return recheck;

            if (Interlocked.CompareExchange(ref _isRebuilding, 1, 0) != 0)
            {
                _logger.LogWarning("Re-entrancy detected in static funds build. Falling back to direct query.");
                return await RebuildAsync(ct);
            }

            try
            {
                var rebuilt = await RebuildAsync(ct);
                if (rebuilt == null || rebuilt.Count == 0 || ct.IsCancellationRequested)
                {
                    _logger.LogWarning("Static funds build yielded empty or cancelled results. Nothing stored in cache.");
                    return rebuilt ?? new Dictionary<int, CachedFundStatic>();
                }

                await _state.SetAsync(key, rebuilt, L1Ttl, ct);
                _state.RecordRebuild();
                _cooldownUntilUtc = null;
                return rebuilt;
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Static funds cache build was cancelled.");
                throw;
            }
            catch (Exception ex)
            {
                _cooldownUntilUtc = DateTime.UtcNow.AddSeconds(30);
                _logger.LogError(ex, "Failed to rebuild static funds cache. 30s cooldown applied.");
                return await RebuildAsync(ct);
            }
            finally
            {
                Interlocked.Exchange(ref _isRebuilding, 0);
            }
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<Dictionary<int, CachedFundStatic>> RebuildAsync(CancellationToken ct)
    {
        using var scope = _scopes.CreateScope();
        var fundRepo = scope.ServiceProvider.GetRequiredService<IFundRepository>();
        var analysisRepo = scope.ServiceProvider.GetRequiredService<IFundAnalysisRepository>();
        var similarRepo = scope.ServiceProvider.GetRequiredService<IFundSimilarRepository>();
        var overrideRepo = scope.ServiceProvider.GetRequiredService<IFundCategoryOverrideRepository>();

        var allFunds = await fundRepo.GetAllStaticAsync(ct);
        var allAnalyses = await analysisRepo.GetAllAsync(ct);
        var analysesByFundId = allAnalyses.ToDictionary(a => a.FundId);

        var allSimilarLinks = await similarRepo.GetAllSimilarLinksAsync(ct);
        var similarsByFundId = allSimilarLinks
            .GroupBy(s => s.FundId)
            .ToDictionary(g => g.Key, g => g.Select(x => x.SimilarFundId).ToList());

        var allOverrides = await overrideRepo.GetAllAsync(ct);
        var overridesByFundId = allOverrides
            .Where(o => o.Action == OverrideAction.Include)
            .GroupBy(o => o.FundId)
            .ToDictionary(g => g.Key, g => g.Select(x => x.CategoryId).ToList());

        var classDataset = await _classificationCache.GetAsync(ct);
        var result = new Dictionary<int, CachedFundStatic>(allFunds.Count);

        foreach (var f in allFunds)
        {
            CachedFundAnalysis? cachedAnalysis = null;
            if (analysesByFundId.TryGetValue(f.Id, out var analysis) && analysis != null)
            {
                cachedAnalysis = new CachedFundAnalysis
                {
                    PerformanceScore = analysis.PerformanceScore,
                    RiskScore = analysis.RiskScore,
                    CostScore = analysis.CostScore,
                    StabilityScore = analysis.StabilityScore,
                    DiversificationScore = analysis.DiversificationScore,
                    TotalScore = analysis.TotalScore,
                    Cagr = analysis.Cagr,
                    Alpha = analysis.Alpha,
                    Volatility = analysis.Volatility,
                    Consistency = analysis.Consistency,
                    MaxDrawdown = analysis.MaxDrawdown,
                    SharpeRatio = analysis.SharpeRatio,
                    WeightsJson = analysis.WeightsJson,
                    PerformanceExplanationAr = analysis.PerformanceExplanationAr,
                    PerformanceExplanationEn = analysis.PerformanceExplanationEn,
                    RiskExplanationAr = analysis.RiskExplanationAr,
                    RiskExplanationEn = analysis.RiskExplanationEn,
                    CostExplanationAr = analysis.CostExplanationAr,
                    CostExplanationEn = analysis.CostExplanationEn,
                    StabilityExplanationAr = analysis.StabilityExplanationAr,
                    StabilityExplanationEn = analysis.StabilityExplanationEn,
                    DiversificationExplanationAr = analysis.DiversificationExplanationAr,
                    DiversificationExplanationEn = analysis.DiversificationExplanationEn,
                    CalculatedAt = analysis.CalculatedAt
                };
            }

            classDataset.EffectiveByFundId.TryGetValue(f.Id, out var eff);
            similarsByFundId.TryGetValue(f.Id, out var simList);
            overridesByFundId.TryGetValue(f.Id, out var catList);

            result[f.Id] = new CachedFundStatic
            {
                Id = f.Id,
                SndukId = f.SndukId,
                PublicId = f.PublicId,
                Slug = f.Slug,
                NameAr = f.NameAr,
                DisplayName = f.DisplayName,
                NameEn = f.NameEn,
                IsNameManuallyEdited = f.IsNameManuallyEdited,
                IsDescriptionManuallyEdited = f.IsDescriptionManuallyEdited,
                Code = f.Code,
                Type = f.Type,
                TypeNameAr = f.TypeNameAr,
                TypeNameEn = f.TypeNameEn,
                RiskLevel = f.RiskLevel,
                IsIslamic = f.IsIslamic,
                IsFeatured = f.IsFeatured,
                IsActive = f.IsActive,
                TotalScore = f.TotalScore,
                Aum = f.Aum,
                ManagementFee = f.ManagementFee,
                MinimumInvestment = f.MinimumInvestment,
                Currency = f.Currency,
                AssetManagerId = f.AssetManagerId,
                AssetManagerName = f.AssetManagerName,
                AssetManagerNameEn = f.AssetManagerNameEn,
                AssetManagerCode = f.AssetManagerCode,
                LogoUrl = f.LogoUrl,
                LocalLogoPath = f.LocalLogoPath,
                DescriptionAr = f.DescriptionAr,
                DescriptionEn = f.DescriptionEn,
                InvestmentStrategy = f.InvestmentStrategy,
                InceptionDate = f.InceptionDate,
                ProspectusUrl = f.ProspectusUrl,
                LastSyncedAt = f.LastSyncedAt,
                EffectiveClassification = eff,
                Analysis = cachedAnalysis,
                SimilarFundIds = simList ?? new List<int>(),
                CategoryIds = catList ?? new List<int>()
            };
        }

        return result;
    }
}
