using MediatR;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Features.Scraping.DTOs;
using Meezan.Application.Features.Stocks.Queries.GetStock;
using Meezan.Application.Features.Stocks.Queries.GetStocks;
using Meezan.Application.Features.Stocks.Queries.GetStockSupportResistance;
using Meezan.WebApi.Common;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Meezan.WebApi.Controllers.Public;

/// <summary>
/// Provides public EGX stocks listings, detailed market data, fair value breakdowns, and support/resistance levels.
/// </summary>
[ApiController]
[Route("api/stocks")]
public class StocksController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<StocksController> _logger;

    public StocksController(
        IMediator mediator,
        ILogger<StocksController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Returns paginated stocks with filtering and sorting.
    /// </summary>
    /// <param name="page">Optional page number.</param>
    /// <param name="pageSize">Optional page size.</param>
    /// <param name="sortBy">Optional field name to sort by.</param>
    /// <param name="sortDir">Optional sort direction (asc or desc).</param>
    /// <param name="search">Optional search term for ticker or name.</param>
    /// <param name="indexCode">Optional single index code filter.</param>
    /// <param name="indexCodes">Optional multiple index code filters.</param>
    /// <param name="sectorId">Optional sector ID filter.</param>
    /// <param name="shariahStatus">Optional single Shariah status filter.</param>
    /// <param name="shariahStatuses">Optional multiple Shariah status filters.</param>
    /// <param name="priceComparison">Optional fair value price comparison filter.</param>
    /// <param name="minCompliantSources">Optional minimum compliant Shariah sources filter.</param>
    /// <param name="minPeRatio">Optional minimum P/E ratio filter.</param>
    /// <param name="maxPeRatio">Optional maximum P/E ratio filter.</param>
    /// <param name="minPbRatio">Optional minimum P/B ratio filter.</param>
    /// <param name="maxPbRatio">Optional maximum P/B ratio filter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated list of stocks matching the provided criteria.</returns>
    /// <response code="200">Stocks retrieved successfully.</response>
    /// <response code="400">Failed to retrieve stocks.</response>
    [HttpGet]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead60Policy)]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<StockListItemDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<StockListItemDto>>>> GetAll(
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
        var query = new GetStocksQuery(
            page, pageSize, sortBy, sortDir, search, indexCode, indexCodes, sectorId,
            shariahStatus, shariahStatuses, priceComparison, minCompliantSources,
            minPeRatio, maxPeRatio, minPbRatio, maxPbRatio);
        var result = await _mediator.Send(query, cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get stocks failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        var data = new PaginationDto<StockListItemDto>
        {
            TotalItems = result.Data?.TotalCount ?? 0,
            TotalPages = result.Data?.TotalPages ?? 0,
            Items = result.Data?.Items ?? new List<StockListItemDto>()
        };

        if (data.Items.Count == 0)
        {
            _logger.LogWarning(
                "Get stocks returned empty | TraceId={TraceId}",
                HttpContext.TraceIdentifier);

            return Ok(new ApiHttpResponse<PaginationDto<StockListItemDto>>(
                Message: "No stocks found",
                TraceId: HttpContext.TraceIdentifier,
                Data: data));
        }

        return Ok(new ApiHttpResponse<PaginationDto<StockListItemDto>>(
            Message: "Stocks retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: data));
    }

    /// <summary>
    /// Returns full market data and fair value breakdown for a single stock.
    /// </summary>
    /// <param name="ticker">Stock ticker symbol.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Market data and fair value breakdown for the stock.</returns>
    /// <response code="200">Market data retrieved successfully.</response>
    /// <response code="400">Failed to retrieve market data.</response>
    /// <response code="404">Stock not found.</response>
    [HttpGet("{ticker}/market-data")]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead60Policy)]
    [ProducesResponseType(typeof(ApiHttpResponse<MarketDataDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<MarketDataDto>>> GetMarketData(
        [FromRoute] string ticker,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetStockQuery(ticker), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get stock market data failed | Ticker={Ticker} | Reason={Reason} | TraceId={TraceId}",
                ticker,
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        return Ok(new ApiHttpResponse<MarketDataDto>(
            Message: "Market data retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }

    /// <summary>
    /// Returns support and resistance levels for a single stock.
    /// </summary>
    /// <param name="ticker">Stock ticker symbol.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Support and resistance technical levels for the stock.</returns>
    /// <response code="200">Support and resistance levels retrieved successfully.</response>
    /// <response code="400">Failed to retrieve support and resistance levels.</response>
    /// <response code="404">Stock not found.</response>
    [HttpGet("{ticker}/support-resistance")]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead60Policy)]
    [ProducesResponseType(typeof(ApiHttpResponse<SupportResistanceDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<SupportResistanceDto>>> GetSupportResistance(
        [FromRoute] string ticker,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetStockSupportResistanceQuery(ticker), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get support and resistance failed | Ticker={Ticker} | Reason={Reason} | TraceId={TraceId}",
                ticker,
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        return Ok(new ApiHttpResponse<SupportResistanceDto>(
            Message: "Support and resistance levels retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }
}
