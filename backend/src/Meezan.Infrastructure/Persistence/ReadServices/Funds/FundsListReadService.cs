using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Queries.Funds;
using Meezan.Application.Common.Interfaces.ReadServices.Funds;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Caching;
using Meezan.Application.Common.Models.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Funds.Details;
using Meezan.Application.Features.Funds.Listing.Dtos;
using Meezan.Application.Features.Funds.Listing.Queries.GetFunds;
using Meezan.Application.Features.Funds.Listing.Queries.GetFunds.Helpers;
using Meezan.Domain.Entities;
using Meezan.Domain.Services;
using Microsoft.Extensions.Options;

namespace Meezan.Infrastructure.Persistence.ReadServices.Funds;

public sealed class FundsListReadService : IFundsListReadService
{
    private readonly IFundRepository _fundRepo;
    private readonly IFundReadQuery _readQuery;
    private readonly IFundDetailQuery _detailQuery;
    private readonly IFundCacheService _cacheService;
    private readonly IOptions<FundCacheOptions> _options;

    public FundsListReadService(
        IFundRepository fundRepo,
        IFundReadQuery readQuery,
        IFundDetailQuery detailQuery,
        IFundCacheService cacheService,
        IOptions<FundCacheOptions> options)
    {
        _fundRepo = fundRepo;
        _readQuery = readQuery;
        _detailQuery = detailQuery;
        _cacheService = cacheService;
        _options = options;
    }

    public async Task<ApiResponse<FundListResultDto>> GetFundsAsync(
        GetFundsQuery request,
        CancellationToken cancellationToken = default)
    {
        if (!_options.Value.Enabled)
        {
            return await HandleDirectDbQueryAsync(request, cancellationToken);
        }

        var staticFundsMap = await _cacheService.GetStaticFundsAsync(cancellationToken);
        var classDataset = await _cacheService.GetClassificationDatasetAsync(cancellationToken);

        HashSet<int>? allowedFundIds = null;
        bool isEmptyFilter = false;

        foreach (var (slug, desc) in new[] { (request.Node, true), (request.Type, true), (request.SubType, true), (request.Leaf, false) })
        {
            var set = ResolveNodeFundIds(classDataset, slug, desc);
            if (set == null) continue;
            if (set.Count == 0) { isEmptyFilter = true; break; }
            allowedFundIds = allowedFundIds == null ? set : new HashSet<int>(allowedFundIds.Where(set.Contains));
            if (allowedFundIds.Count == 0) { isEmptyFilter = true; break; }
        }

        var candidates = new List<CachedFundStatic>();
        FundRiskLevel? parsedRiskLevel = null;

        if (!string.IsNullOrWhiteSpace(request.RiskLevel))
        {
            if (Enum.TryParse<FundRiskLevel>(request.RiskLevel.Trim(), true, out var parsed) && Enum.IsDefined(parsed))
            {
                parsedRiskLevel = parsed;
            }
            else
            {
                return ApiResponse<FundListResultDto>.Success(new FundListResultDto
                {
                    Items = [],
                    TotalCount = 0,
                    Page = request.Page,
                    PageSize = request.PageSize,
                    TotalPages = 0
                });
            }
        }

        if (!isEmptyFilter)
        {
            foreach (var (fId, sf) in staticFundsMap)
            {
                if (!sf.IsActive) continue;
                if (allowedFundIds != null && !allowedFundIds.Contains(fId)) continue;

                if (!string.IsNullOrWhiteSpace(request.Search))
                {
                    var q = request.Search.Trim();
                    var match = (sf.NameAr != null && sf.NameAr.Contains(q, StringComparison.OrdinalIgnoreCase))
                        || (sf.DisplayName != null && sf.DisplayName.Contains(q, StringComparison.OrdinalIgnoreCase))
                        || (sf.NameEn != null && sf.NameEn.Contains(q, StringComparison.OrdinalIgnoreCase))
                        || (sf.Code != null && sf.Code.Contains(q, StringComparison.OrdinalIgnoreCase))
                        || (sf.AssetManagerName != null && sf.AssetManagerName.Contains(q, StringComparison.OrdinalIgnoreCase));
                    if (!match) continue;
                }

                if (parsedRiskLevel.HasValue && sf.RiskLevel != parsedRiskLevel.Value) continue;
                if (request.AssetManagerId.HasValue && sf.AssetManagerId != request.AssetManagerId.Value) continue;
                if (request.IsIslamic.HasValue && sf.IsIslamic != request.IsIslamic.Value) continue;
                if (request.IsFeatured.HasValue && sf.IsFeatured != request.IsFeatured.Value) continue;
                if (request.CategoryId.HasValue && !sf.CategoryIds.Contains(request.CategoryId.Value)) continue;

                if (request.MinManagementFee.HasValue && (sf.ManagementFee ?? 0) < request.MinManagementFee.Value) continue;
                if (request.MaxManagementFee.HasValue && (sf.ManagementFee ?? 0) > request.MaxManagementFee.Value) continue;

                candidates.Add(sf);
            }
        }

        var isDesc = request.SortDir.Equals("desc", StringComparison.OrdinalIgnoreCase);
        var sortField = request.SortBy?.Trim().ToLowerInvariant();
        var isPriceSort = FundListSorter.IsPriceSort(sortField);

        var candidatePrices = isPriceSort && candidates.Count > 0
            ? await _readQuery.GetPricesForFundsAsync(candidates.Select(c => c.Id).ToList(), cancellationToken)
            : new Dictionary<int, FundPriceDto>();

        candidates = FundListSorter.Sort(candidates, sortField, isDesc, candidatePrices);

        var totalCount = candidates.Count;
        var pageItems = candidates.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToList();
        var pageIds = pageItems.Select(x => x.Id).ToList();

        var pagePrices = isPriceSort && candidates.Count > 0
            ? candidatePrices
            : await _readQuery.GetPricesForFundsAsync(pageIds, cancellationToken);

        var result = pageItems.Select(f =>
        {
            pagePrices.TryGetValue(f.Id, out var p);
            var eff = f.EffectiveClassification;

            return new FundListItemDto
            {
                Id = f.Id,
                Slug = f.Slug,
                NameAr = f.NameAr,
                DisplayName = !string.IsNullOrWhiteSpace(f.DisplayName) ? f.DisplayName : f.NameAr,
                NameEn = f.NameEn,
                Code = f.Code,
                Type = eff != null && !string.IsNullOrWhiteSpace(eff.RootSlug) ? FundTypeCatalog.EnumFor(eff.RootSlug) : f.Type,
                TypeNameAr = eff != null && !string.IsNullOrWhiteSpace(eff.RootNameAr) ? eff.RootNameAr : f.TypeNameAr,
                TypeNameEn = eff != null && !string.IsNullOrWhiteSpace(eff.RootNameEn) ? eff.RootNameEn : f.TypeNameEn,
                TypeSlug = eff != null && !string.IsNullOrWhiteSpace(eff.RootSlug) ? eff.RootSlug : null,
                EffectiveClassification = eff,
                RiskLevel = f.RiskLevel,
                IsIslamic = f.IsIslamic,
                IsFeatured = f.IsFeatured,
                CurrentPrice = p?.CurrentPrice,
                DailyChange = p?.DailyChange,
                Return1M = p?.Return1M,
                Return3M = p?.Return3M,
                Return6M = p?.Return6M,
                Return1Y = p?.Return1Y,
                Return3Y = p?.Return3Y,
                TotalScore = f.TotalScore,
                Aum = f.Aum,
                ManagementFee = f.ManagementFee,
                MinimumInvestment = f.MinimumInvestment,
                Currency = f.Currency,
                AssetManagerId = f.AssetManagerId,
                AssetManagerName = f.AssetManagerName,
                AssetManagerNameEn = f.AssetManagerNameEn,
                LogoUrl = f.LogoUrl,
                LocalLogoPath = f.LocalLogoPath
            };
        }).ToList();

        return ApiResponse<FundListResultDto>.Success(new FundListResultDto
        {
            Items = result,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalPages = (int)Math.Ceiling((double)totalCount / request.PageSize)
        });
    }

    private static HashSet<int>? ResolveNodeFundIds(CachedClassificationDataset classDataset, string? slug, bool descendants)
    {
        if (string.IsNullOrWhiteSpace(slug)) return null;
        var mapped = FundSlugFilterMapper.MapLegacyFilterSlug(slug.Trim());
        if (mapped == null) return new HashSet<int>();
        if (!classDataset.SlugToNodeId.TryGetValue(mapped, out var nodeId)) return new HashSet<int>();

        if (descendants)
        {
            return classDataset.NodeDescendantFundIds.TryGetValue(nodeId, out var set) ? set : new HashSet<int>();
        }

        return classDataset.EffectiveByFundId
            .Where(kv => kv.Value.NodeId == nodeId)
            .Select(kv => kv.Key)
            .ToHashSet();
    }

    private async Task<ApiResponse<FundListResultDto>> HandleDirectDbQueryAsync(
        GetFundsQuery request,
        CancellationToken cancellationToken)
    {
        var filter = new FundListFilter
        {
            Search = request.Search,
            Type = request.Type,
            RiskLevel = request.RiskLevel,
            AssetManagerId = request.AssetManagerId,
            IsIslamic = request.IsIslamic,
            IsFeatured = request.IsFeatured,
            CategoryId = request.CategoryId,
            MinManagementFee = request.MinManagementFee,
            MaxManagementFee = request.MaxManagementFee,
            MinInvestment = request.MinInvestment,
            MaxInvestment = request.MaxInvestment,
            SortBy = request.SortBy,
            SortDir = request.SortDir,
            Page = request.Page,
            PageSize = request.PageSize
        };

        var (items, totalCount) = await _fundRepo.QueryPagedAsync(filter, cancellationToken);
        var pageIds = items.Select(x => x.Id).ToList();
        var pricesMap = await _readQuery.GetPricesForFundsAsync(pageIds, cancellationToken);
        var (overrides, defs) = await _readQuery.LoadEffectiveTypesAsync(pageIds, cancellationToken);
        var classCtx = await _detailQuery.LoadContextAsync(cancellationToken);
        var classEff = await _detailQuery.ResolveEffectiveManyAsync(items, classCtx);

        var result = items.Select(f =>
        {
            pricesMap.TryGetValue(f.Id, out var p);
            var dto = new FundListItemDto
            {
                Id = f.Id,
                Slug = f.Slug,
                NameAr = f.NameAr,
                DisplayName = !string.IsNullOrWhiteSpace(f.DisplayName) ? f.DisplayName : f.NameAr,
                NameEn = f.NameEn,
                Code = f.Code,
                Type = f.Type,
                TypeNameAr = f.TypeNameAr,
                TypeNameEn = f.TypeNameEn,
                RiskLevel = f.RiskLevel,
                IsIslamic = f.IsIslamic,
                IsFeatured = f.IsFeatured,
                CurrentPrice = p?.CurrentPrice ?? f.CurrentPrice,
                DailyChange = p?.DailyChange ?? f.DailyChange,
                Return1M = p?.Return1M ?? f.Return1M,
                Return3M = p?.Return3M ?? f.Return3M,
                Return6M = p?.Return6M ?? f.Return6M,
                Return1Y = p?.Return1Y ?? f.Return1Y,
                Return3Y = p?.Return3Y ?? f.Return3Y,
                TotalScore = f.TotalScore,
                Aum = f.Aum,
                ManagementFee = f.ManagementFee,
                MinimumInvestment = f.MinimumInvestment,
                Currency = f.Currency,
                AssetManagerId = f.AssetManagerId,
                AssetManagerName = f.AssetManagerName,
                AssetManagerNameEn = f.AssetManagerNameEn,
                LogoUrl = f.LogoUrl,
                LocalLogoPath = f.LocalLogoPath
            };
            FundMappingExtensions.ApplyType(dto, f, overrides, defs);
            FundMappingExtensions.ApplyClassification(dto, f, classEff);
            return dto;
        }).ToList();

        return ApiResponse<FundListResultDto>.Success(new FundListResultDto
        {
            Items = result,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalPages = (int)Math.Ceiling((double)totalCount / request.PageSize)
        });
    }
}
