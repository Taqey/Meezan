using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.ReadServices.Assistant;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Features.Assistant.Dtos;
using Meezan.Application.Features.Assistant.Queries.RecommendFunds.Helpers;
using Meezan.Application.Features.Funds.Listing.Dtos;
using Meezan.Application.Features.Funds.Listing.Queries.GetFunds;

namespace Meezan.Infrastructure.Persistence.ReadServices.Assistant;

public sealed class FundRecommendationsReadService : IFundRecommendationsReadService
{
    private readonly IMediator _mediator;
    private readonly IFundPriceHistoryRepository _historyRepo;
    private readonly IMarketCacheService _cache;

    public FundRecommendationsReadService(
        IMediator mediator,
        IFundPriceHistoryRepository historyRepo,
        IMarketCacheService cache)
    {
        _mediator = mediator;
        _historyRepo = historyRepo;
        _cache = cache;
    }

    public async Task<PaginationDto<FundRecommendationDto>> ReadRecommendationsAsync(
        List<string> buckets,
        bool halalOnly,
        CancellationToken cancellationToken)
    {
        var requested = buckets
            .Where(b => !string.IsNullOrWhiteSpace(b))
            .Select(b => b.Trim().ToLowerInvariant())
            .Distinct()
            .Take(10)
            .ToList();

        if (requested.Count == 0)
            return new PaginationDto<FundRecommendationDto>();

        var recCacheKey = $"assistant:rec:{halalOnly}:{string.Join(',', requested)}";
        var cachedRecs = await _cache.GetAsync<PaginationDto<FundRecommendationDto>>(recCacheKey, cancellationToken);
        if (cachedRecs is not null)
            return cachedRecs;

        var allFunds = new List<FundListItemDto>(200);
        for (var page = 1; page <= 3; page++)
        {
            var res = await _mediator.Send(new GetFundsQuery
            {
                IsIslamic = null,
                SortBy = "return1Y",
                SortDir = "desc",
                Page = page,
                PageSize = 100
            }, cancellationToken);

            if (!res.IsSuccess || res.Data == null || res.Data.Items.Count == 0)
                break;

            allFunds.AddRange(res.Data.Items);
            if (allFunds.Count >= res.Data.TotalCount || res.Data.Items.Count < 100)
                break;
        }

        if (allFunds.Count == 0)
            return new PaginationDto<FundRecommendationDto>();

        var usedIds = new HashSet<int>();
        var output = new List<FundRecommendationDto>();

        foreach (var bucket in requested)
        {
            var pick = await FundBucketPicker.PickForBucketAsync(
                bucket, allFunds, halalOnly, usedIds, _historyRepo, _cache, cancellationToken);

            if (pick.Primary is not null)
            {
                usedIds.Add(pick.Primary.Raw.Fund.Id);
                output.Add(FundRecommendationMapper.Map(bucket, halalOnly, pick));
            }
        }

        var pageResult = new PaginationDto<FundRecommendationDto>
        {
            TotalItems = output.Count,
            TotalPages = output.Count > 0 ? 1 : 0,
            Items = output
        };

        await _cache.SetAsync(recCacheKey, pageResult, TimeSpan.FromMinutes(5), cancellationToken);
        return pageResult;
    }
}
