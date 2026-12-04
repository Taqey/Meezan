using MediatR;
using Meezan.Application.Features.Scraping.DTOs;
using Meezan.Application.Features.Scraping.Queries.GetMarketData;
using Meezan.Application.Features.Scraping.Queries.GetStocksList;
using Meezan.Application.Features.Scraping.Queries.GetSupportResistance;
using Meezan.WebApi.Common;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Meezan.WebApi.Controllers.Public;

[ApiController]
[Route("api/stocks")]
public class StocksController : ControllerBase
{
    private readonly ISender _sender;

    public StocksController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Returns paginated stocks with filtering and sorting.
    /// </summary>
    [HttpGet]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead60Policy)]
    [ProducesResponseType(typeof(Meezan.Application.Common.PagedResult<StockListItemDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? page,
        [FromQuery] int? pageSize,
        [FromQuery] string? sortBy,
        [FromQuery] string? sortDir,
        [FromQuery] string? search,
        [FromQuery] string? indexCode,
        [FromQuery] string[]? indexCodes,
        [FromQuery] int? sectorId,
        [FromQuery] string? shariahStatus,
        [FromQuery] string[]? shariahStatuses,
        [FromQuery] string? priceComparison,
        [FromQuery] int? minCompliantSources,
        [FromQuery] decimal? minPeRatio,
        [FromQuery] decimal? maxPeRatio,
        [FromQuery] decimal? minPbRatio,
        [FromQuery] decimal? maxPbRatio,
        CancellationToken cancellationToken)
    {
        var query = new GetStocksListQuery(
            page, pageSize, sortBy, sortDir, search, indexCode, indexCodes, sectorId,
            shariahStatus, shariahStatuses, priceComparison, minCompliantSources,
            minPeRatio, maxPeRatio, minPbRatio, maxPbRatio);
        var result = await _sender.Send(query, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Returns full market data and fair value breakdown for a single stock.
    /// </summary>
    [HttpGet("{ticker}/market-data")]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead60Policy)]
    [ProducesResponseType(typeof(MarketDataDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMarketData(
        [FromRoute] string ticker,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetMarketDataQuery(ticker), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Returns support and resistance levels for a single stock.
    /// </summary>
    [HttpGet("{ticker}/support-resistance")]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead60Policy)]
    [ProducesResponseType(typeof(SupportResistanceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSupportResistance(
        [FromRoute] string ticker,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetSupportResistanceQuery(ticker), cancellationToken);
        return result.ToActionResult();
    }
}
