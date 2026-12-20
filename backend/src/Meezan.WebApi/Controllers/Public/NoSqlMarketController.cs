using MediatR;
using Meezan.Application.Features.NoSqlMarket.Dtos;
using Meezan.Application.Features.NoSqlMarket.Queries.GetNoSqlFundHistory;
using Meezan.Application.Features.NoSqlMarket.Queries.GetNoSqlHealth;
using Meezan.Application.Features.NoSqlMarket.Queries.GetNoSqlSimilarFundsGraph;
using Meezan.Application.Features.NoSqlMarket.Queries.GetNoSqlStockSnapshot;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Meezan.WebApi.Controllers.Public;

/// <summary>
/// Exposes the 4-layer data pipeline (L1 OutputCache -> L2 Redis -> L3 MongoDB -> L4 SQL Server)
/// for time-series fund NAV history, stock snapshots, and MongoDB graph similarity queries.
/// </summary>
[ApiController]
[Route("api/nosql")]
public sealed class NoSqlMarketController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<NoSqlMarketController> _logger;

    public NoSqlMarketController(
        IMediator mediator,
        ILogger<NoSqlMarketController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Returns health and connectivity status for the Redis and MongoDB layers.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>NoSQL pipeline health status.</returns>
    /// <response code="200">NoSQL health status retrieved successfully.</response>
    /// <response code="400">Failed to retrieve NoSQL health status.</response>
    [HttpGet("health")]
    [ProducesResponseType(typeof(ApiHttpResponse<NoSqlHealthDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<NoSqlHealthDto>>> GetHealth(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetNoSqlHealthQuery(), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get NoSQL health failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                HttpContext.TraceIdentifier);

            return BadRequest(new ApiErrorResponse(result.Message, HttpContext.TraceIdentifier));
        }

        return Ok(new ApiHttpResponse<NoSqlHealthDto>(
            Message: "NoSQL health retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }

    /// <summary>
    /// Returns time-series NAV history for a mutual fund across the requested range.
    /// </summary>
    /// <param name="slug">Unique fund slug identifier.</param>
    /// <param name="range">Requested time range (defaults to 1Y).</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Historical NAV series for the fund.</returns>
    /// <response code="200">Fund history retrieved successfully.</response>
    /// <response code="400">Failed to retrieve fund history.</response>
    [HttpGet("funds/{slug}/history")]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead60Policy)]
    [ProducesResponseType(typeof(ApiHttpResponse<NoSqlFundHistoryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<NoSqlFundHistoryDto>>> GetFundHistory(
        [FromRoute] string slug,
        [FromQuery] string range = "1Y",
        CancellationToken ct = default)
    {
        var result = await _mediator.Send(new GetNoSqlFundHistoryQuery(slug, range), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get NoSQL fund history failed | Slug={Slug} | Range={Range} | Reason={Reason} | TraceId={TraceId}",
                slug,
                range,
                result.Message,
                HttpContext.TraceIdentifier);

            return BadRequest(new ApiErrorResponse(result.Message, HttpContext.TraceIdentifier));
        }

        return Ok(new ApiHttpResponse<NoSqlFundHistoryDto>(
            Message: "Fund history retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }

    /// <summary>
    /// Returns a similarity graph of related mutual funds computed from MongoDB graph lookup.
    /// </summary>
    /// <param name="slug">Unique fund slug identifier.</param>
    /// <param name="depth">Traversal depth for similarity graph lookup (defaults to 2).</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Graph of similar funds and relationships.</returns>
    /// <response code="200">Similar funds graph retrieved successfully.</response>
    /// <response code="400">Failed to retrieve similar funds graph.</response>
    [HttpGet("funds/{slug}/similar-graph")]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead60Policy)]
    [ProducesResponseType(typeof(ApiHttpResponse<NoSqlSimilarFundsGraphDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<NoSqlSimilarFundsGraphDto>>> GetSimilarFundsGraph(
        [FromRoute] string slug,
        [FromQuery] int depth = 2,
        CancellationToken ct = default)
    {
        var result = await _mediator.Send(new GetNoSqlSimilarFundsGraphQuery(slug, depth), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get similar funds graph failed | Slug={Slug} | Depth={Depth} | Reason={Reason} | TraceId={TraceId}",
                slug,
                depth,
                result.Message,
                HttpContext.TraceIdentifier);

            return BadRequest(new ApiErrorResponse(result.Message, HttpContext.TraceIdentifier));
        }

        return Ok(new ApiHttpResponse<NoSqlSimilarFundsGraphDto>(
            Message: "Similar funds graph retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }

    /// <summary>
    /// Returns the latest cached or persisted snapshot for a stock ticker.
    /// </summary>
    /// <param name="ticker">Stock ticker symbol.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Latest stock snapshot payload.</returns>
    /// <response code="200">Stock snapshot retrieved successfully.</response>
    /// <response code="404">Stock snapshot not found.</response>
    [HttpGet("stocks/{ticker}/snapshot")]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead60Policy)]
    [ProducesResponseType(typeof(ApiHttpResponse<NoSqlStockSnapshotResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<NoSqlStockSnapshotResultDto>>> GetStockSnapshot(
        [FromRoute] string ticker,
        CancellationToken ct = default)
    {
        var result = await _mediator.Send(new GetNoSqlStockSnapshotQuery(ticker), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get stock snapshot failed | Ticker={Ticker} | Reason={Reason} | TraceId={TraceId}",
                ticker,
                result.Message,
                HttpContext.TraceIdentifier);

            return NotFound(new ApiErrorResponse(result.Message, HttpContext.TraceIdentifier));
        }

        return Ok(new ApiHttpResponse<NoSqlStockSnapshotResultDto>(
            Message: "Stock snapshot retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }
}
