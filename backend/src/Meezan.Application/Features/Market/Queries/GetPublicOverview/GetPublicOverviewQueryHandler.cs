using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Funds.Listing.Dtos;
using Meezan.Application.Features.Funds.Listing.Queries.GetFunds;
using Meezan.Application.Features.Funds.Listing.Queries.GetFundStats;
using Meezan.Application.Features.Indices.DTOs;
using Meezan.Application.Features.Indices.Queries.GetIndices;
using Meezan.Application.Features.Market.DTOs;
using Meezan.Application.Features.Stocks.Queries.GetStocks;

namespace Meezan.Application.Features.Market.Queries.GetPublicOverview;

public sealed class GetPublicOverviewQueryHandler
    : IRequestHandler<GetPublicOverviewQuery, ApiResponse<PublicOverviewDto>>
{
    private readonly IMediator _mediator;

    public GetPublicOverviewQueryHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<ApiResponse<PublicOverviewDto>> Handle(
        GetPublicOverviewQuery request,
        CancellationToken cancellationToken)
    {
        var fundStatsRes = await _mediator.Send(new GetFundStatsQuery(), cancellationToken);
        var topFundsRes = await _mediator.Send(new GetFundsQuery
        {
            Page = 1,
            PageSize = 6,
            SortBy = "return1Y",
            SortDir = "desc"
        }, cancellationToken);
        var indicesRes = await _mediator.Send(new GetIndicesQuery(), cancellationToken);
        var allStocksRes = await _mediator.Send(new GetStocksQuery(
            1, 1, null, null, null, null, null, null,
            null, null, null, null, null, null, null, null), cancellationToken);
        var shariahStocksRes = await _mediator.Send(new GetStocksQuery(
            1, 1, null, null, null, null, null, null,
            "Compliant", null, null, null, null, null, null, null), cancellationToken);

        var fundStats = fundStatsRes.IsSuccess ? fundStatsRes.Data : null;
        var topFunds = topFundsRes.IsSuccess ? (topFundsRes.Data?.Items ?? new List<FundListItemDto>()) : new List<FundListItemDto>();
        var indices = indicesRes.IsSuccess ? (indicesRes.Data ?? new List<IndexSummaryDto>()) : new List<IndexSummaryDto>();
        var totalStocks = allStocksRes.IsSuccess ? (allStocksRes.Data?.TotalCount ?? 0) : 0;
        var shariahStocks = shariahStocksRes.IsSuccess ? (shariahStocksRes.Data?.TotalCount ?? 0) : 0;

        return ApiResponse<PublicOverviewDto>.Success(new PublicOverviewDto(
            TotalFunds: fundStats?.TotalCount ?? 0,
            ShariahFunds: fundStats?.IslamicCount ?? 0,
            TotalStocks: totalStocks,
            ShariahStocks: shariahStocks,
            TotalIndices: indices.Count,
            TopFunds: topFunds,
            Indices: indices));
    }
}
