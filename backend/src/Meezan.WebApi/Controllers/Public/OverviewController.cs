using MediatR;
using Meezan.Application.Features.Funds.Listing.Queries.GetFunds;
using Meezan.Application.Features.Funds.Listing.Queries.GetFundStats;
using Meezan.Application.Features.Indices.Queries.GetIndicesList;
using Meezan.Application.Features.Scraping.Queries.GetStocksList;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Meezan.WebApi.Controllers.Public;

/// <summary>
/// Unified public overview endpoint engineered for the Meezan 2.0 landing showcase.
/// Aggregates live fund, stock, and official index snapshots in a single round-trip.
/// </summary>
[ApiController]
[Route("api/public/overview")]
public class OverviewController : ControllerBase
{
    private readonly ISender _sender;

    public OverviewController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead60Policy)]
    public async Task<IActionResult> GetOverview(CancellationToken cancellationToken)
    {
        var fundStatsRes = await _sender.Send(new GetFundStatsQuery(), cancellationToken);
        var topFundsRes = await _sender.Send(new GetFundsQuery
        {
            Page = 1,
            PageSize = 6,
            SortBy = "return1Y",
            SortDir = "desc"
        }, cancellationToken);
        var indicesRes = await _sender.Send(new GetIndicesListQuery(), cancellationToken);
        var allStocksRes = await _sender.Send(new GetStocksListQuery(
            1, 1, null, null, null, null, null, null,
            null, null, null, null, null, null, null, null), cancellationToken);
        var shariahStocksRes = await _sender.Send(new GetStocksListQuery(
            1, 1, null, null, null, null, null, null,
            "Compliant", null, null, null, null, null, null, null), cancellationToken);

        var fundStats = fundStatsRes.IsSuccess ? fundStatsRes.Value : null;
        var topFunds = topFundsRes.IsSuccess ? topFundsRes.Value.Items : new();
        var indices = indicesRes.IsSuccess ? indicesRes.Value : new();
        var totalStocks = allStocksRes.IsSuccess ? allStocksRes.Value.TotalCount : 0;
        var shariahStocks = shariahStocksRes.IsSuccess ? shariahStocksRes.Value.TotalCount : 0;

        return Ok(new
        {
            totalFunds = fundStats?.TotalCount ?? 0,
            shariahFunds = fundStats?.IslamicCount ?? 0,
            totalStocks,
            shariahStocks,
            totalIndices = indices.Count,
            topFunds,
            indices
        });
    }
}
