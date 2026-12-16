using System.Text.Json;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Caching;
using Meezan.Domain.Entities;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Services.Caching;

public partial class FundCacheService
{
    private DateTime? _staticBuildCooldownUntilUtc;
    private int _isStaticRebuilding = 0;

    public async Task<Dictionary<int, CachedFundStatic>> GetStaticFundsAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var ver = await GetDatasetVersionAsync("catalog", ct);
        var l1Key = $"{_prefix}:L1:static_funds:v{ver}";

        if (_memoryCache.TryGetValue<Dictionary<int, CachedFundStatic>>(l1Key, out var l1Val))
        {
            if (l1Val != null && l1Val.Count > 0)
            {
                Interlocked.Increment(ref _l1Hits);
                return l1Val;
            }
            _memoryCache.Remove(l1Key);
        }

        Interlocked.Increment(ref _l1Misses);

        var l2Key = BuildKey("static_funds", ver);
        if (IsRedisAvailable())
        {
            try
            {
                var db = _redis!.GetDatabase();
                var raw = await db.StringGetAsync(l2Key);
                if (raw.HasValue)
                {
                    var cached = JsonSerializer.Deserialize<Dictionary<int, CachedFundStatic>>(raw.ToString());
                    if (cached != null && cached.Count > 0)
                    {
                        Interlocked.Increment(ref _l2Hits);
                        _memoryCache.Set(l1Key, cached, TimeSpan.FromMinutes(10));
                        return cached;
                    }
                }
            }
            catch (Exception ex)
            {
                RecordRedisFailure(ex);
            }
        }

        Interlocked.Increment(ref _l2Misses);

        if (_staticBuildCooldownUntilUtc.HasValue && DateTime.UtcNow < _staticBuildCooldownUntilUtc.Value)
        {
            _logger.LogWarning("Fund static cache build cooldown active until {CooldownUntil}. Falling back to direct build without caching.", _staticBuildCooldownUntilUtc.Value);
            return await ExecuteDirectStaticFundsQueryAsync(ct);
        }

        await _staticFundsLock.WaitAsync(ct);
        try
        {
            if (_memoryCache.TryGetValue<Dictionary<int, CachedFundStatic>>(l1Key, out var recheck) && recheck != null && recheck.Count > 0)
            {
                return recheck;
            }

            if (Interlocked.CompareExchange(ref _isStaticRebuilding, 1, 0) != 0)
            {
                _logger.LogWarning("Re-entrancy detected in static funds build. Falling back to direct query.");
                return await ExecuteDirectStaticFundsQueryAsync(ct);
            }

            try
            {
                var rebuilt = await RebuildStaticFundsAsync(ct);

                if (rebuilt == null || rebuilt.Count == 0 || ct.IsCancellationRequested)
                {
                    _logger.LogWarning("Static funds build yielded empty or cancelled results. Nothing stored in cache.");
                    return rebuilt ?? new Dictionary<int, CachedFundStatic>();
                }

                _memoryCache.Set(l1Key, rebuilt, TimeSpan.FromMinutes(10));

                if (IsRedisAvailable())
                {
                    try
                    {
                        var db = _redis!.GetDatabase();
                        var json = JsonSerializer.Serialize(rebuilt);
                        await db.StringSetAsync(l2Key, json, TimeSpan.FromDays(7));
                    }
                    catch (Exception ex)
                    {
                        RecordRedisFailure(ex);
                    }
                }

                _lastRebuildUtc = DateTime.UtcNow;
                _staticBuildCooldownUntilUtc = null;
                return rebuilt;
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Static funds cache build was cancelled.");
                throw;
            }
            catch (Exception ex)
            {
                _staticBuildCooldownUntilUtc = DateTime.UtcNow.AddSeconds(30);
                _logger.LogError(ex, "Failed to rebuild static funds cache. 30s cooldown applied. Falling back to direct SQL query.");
                return await ExecuteDirectStaticFundsQueryAsync(ct);
            }
            finally
            {
                Interlocked.Exchange(ref _isStaticRebuilding, 0);
            }
        }
        finally
        {
            _staticFundsLock.Release();
        }
    }

    private async Task<Dictionary<int, CachedFundStatic>> ExecuteDirectStaticFundsQueryAsync(CancellationToken ct)
    {
        return await RebuildStaticFundsAsync(ct);
    }

    private async Task<Dictionary<int, CachedFundStatic>> RebuildStaticFundsAsync(CancellationToken ct)
    {
        using var scope = _services.CreateScope();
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

        var classDataset = await GetClassificationDatasetAsync(ct);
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
