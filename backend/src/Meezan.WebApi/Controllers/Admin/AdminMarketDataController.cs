using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Features.Stocks.Commands.UpdateStockDataStatus;
using Meezan.Application.Features.Stocks.Commands.UpdateStockMarketData;
using Meezan.Application.Features.Stocks.Queries.GetAdminStocksLookup;
using Meezan.Application.Features.Stocks.Queries.GetStockDataStatuses;
using Meezan.WebApi.Common;
using Meezan.WebApi.Contracts.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Admin;

/// <summary>
/// Provides admin endpoints for inspecting stock data statuses and manually updating stock market data.
/// </summary>
[ApiController]
[Route("api/admin/market-data")]
[Authorize(Roles = "Admin")]
public class AdminMarketDataController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AdminMarketDataController> _logger;

    public AdminMarketDataController(
        IMediator mediator,
        ILogger<AdminMarketDataController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Returns all stocks formatted for admin lookup pickers.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated list of stock lookup entries.</returns>
    /// <response code="200">Stock lookup items retrieved successfully.</response>
    [HttpGet("stocks")]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<AdminStockLookupItem>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<AdminStockLookupItem>>>> GetAllStocksForLookup(
        CancellationToken cancellationToken)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetAdminStocksLookupQuery(), cancellationToken);
        var data = result.Data ?? new PaginationDto<AdminStockLookupItem>();

        if (data.Items.Count == 0)
        {
            _logger.LogWarning("Admin stock lookup returned empty | TraceId={TraceId}", traceId);
            return Ok(new ApiHttpResponse<PaginationDto<AdminStockLookupItem>>(
                Message: "No stocks found",
                TraceId: traceId,
                Data: data));
        }

        return Ok(new ApiHttpResponse<PaginationDto<AdminStockLookupItem>>(
            Message: "Stocks retrieved successfully",
            TraceId: traceId,
            Data: data));
    }

    /// <summary>
    /// Returns data status metadata for all stocks.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated list of stock data status items.</returns>
    /// <response code="200">Stock data statuses retrieved successfully.</response>
    [HttpGet("data-status")]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<StockDataStatusItem>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<StockDataStatusItem>>>> GetAllDataStatuses(
        CancellationToken cancellationToken)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetStockDataStatusesQuery(), cancellationToken);
        var data = result.Data ?? new PaginationDto<StockDataStatusItem>();

        if (data.Items.Count == 0)
        {
            _logger.LogWarning("Admin stock data statuses returned empty | TraceId={TraceId}", traceId);
            return Ok(new ApiHttpResponse<PaginationDto<StockDataStatusItem>>(
                Message: "No stock data statuses found",
                TraceId: traceId,
                Data: data));
        }

        return Ok(new ApiHttpResponse<PaginationDto<StockDataStatusItem>>(
            Message: "Stock data statuses retrieved successfully",
            TraceId: traceId,
            Data: data));
    }

    /// <summary>
    /// Updates the data status flag for a specific stock ticker.
    /// </summary>
    /// <param name="ticker">Stock ticker symbol.</param>
    /// <param name="request">New data status payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Updated stock data status item.</returns>
    /// <response code="200">Stock data status updated successfully.</response>
    /// <response code="400">Invalid status value.</response>
    /// <response code="404">Stock not found.</response>
    [HttpPatch("{ticker}/data-status")]
    [ProducesResponseType(typeof(ApiHttpResponse<StockDataStatusItem>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<StockDataStatusItem>>> UpdateDataStatus(
        [FromRoute] string ticker,
        [FromBody] UpdateDataStatusRequest request,
        CancellationToken cancellationToken)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new UpdateStockDataStatusCommand(ticker, request.DataStatus), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Update stock data status failed | Ticker={Ticker} | Reason={Reason} | TraceId={TraceId}",
                ticker,
                result.Message,
                traceId);

            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<StockDataStatusItem>(
            Message: "Stock data status updated successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Manually updates market data fields for a specific stock ticker.
    /// </summary>
    /// <param name="ticker">Stock ticker symbol.</param>
    /// <param name="request">Manual market data update payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Summary of updated market data fields.</returns>
    /// <response code="200">Stock market data updated successfully.</response>
    /// <response code="404">Stock not found.</response>
    [HttpPatch("{ticker}")]
    [ProducesResponseType(typeof(ApiHttpResponse<ManualMarketDataUpdateResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<ManualMarketDataUpdateResponse>>> UpdateMarketData(
        [FromRoute] string ticker,
        [FromBody] ManualMarketDataUpdateRequest request,
        CancellationToken cancellationToken)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new UpdateStockMarketDataCommand(ticker, request), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Manual market data update failed | Ticker={Ticker} | Reason={Reason} | TraceId={TraceId}",
                ticker,
                result.Message,
                traceId);

            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<ManualMarketDataUpdateResponse>(
            Message: "Stock market data updated successfully",
            TraceId: traceId,
            Data: result.Data));
    }
}
