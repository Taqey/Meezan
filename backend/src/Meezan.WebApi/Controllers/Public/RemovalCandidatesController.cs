using MediatR;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Features.Stocks.RemovalCandidates.Commands.ConfirmStockRemovals;
using Meezan.Application.Features.Stocks.RemovalCandidates.Commands.ReactivateStocks;
using Meezan.Application.Features.Stocks.RemovalCandidates.DTOs;
using Meezan.Application.Features.Stocks.RemovalCandidates.Queries.GetStockRemovalCandidates;
using Meezan.Application.Features.Scraping.Commands.RefreshSelectedStocks;
using Meezan.WebApi.Common;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.Contracts.RemovalCandidates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Public;

/// <summary>
/// Provides the operator review checklist for stale, missing, or deactivated stocks.
/// No automated pipeline action mutates these stocks without explicit operator confirmation.
/// </summary>
[ApiController]
[Route("api/scraping/removal-candidates")]
public class RemovalCandidatesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<RemovalCandidatesController> _logger;

    public RemovalCandidatesController(
        IMediator mediator,
        ILogger<RemovalCandidatesController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Returns every stock that is stale, old, deactivated, or missing market data.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated list of removal candidates for operator review.</returns>
    /// <response code="200">Removal candidates retrieved successfully.</response>
    /// <response code="400">Failed to retrieve removal candidates.</response>
    [HttpGet]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<RemovalCandidateDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<RemovalCandidateDto>>>> GetRemovalCandidates(
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetStockRemovalCandidatesQuery(), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get removal candidates failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        var items = result.Data ?? new List<RemovalCandidateDto>();
        var data = new PaginationDto<RemovalCandidateDto>
        {
            TotalItems = items.Count,
            TotalPages = items.Count == 0 ? 0 : 1,
            Items = items
        };

        if (items.Count == 0)
        {
            _logger.LogWarning(
                "Get removal candidates returned empty | TraceId={TraceId}",
                HttpContext.TraceIdentifier);

            return Ok(new ApiHttpResponse<PaginationDto<RemovalCandidateDto>>(
                Message: "No removal candidates found",
                TraceId: HttpContext.TraceIdentifier,
                Data: data));
        }

        return Ok(new ApiHttpResponse<PaginationDto<RemovalCandidateDto>>(
            Message: "Removal candidates retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: data));
    }

    /// <summary>
    /// Soft-deactivates only the explicitly checked stocks (IsActive = false).
    /// </summary>
    /// <param name="request">Selected tickers and optional deactivation reason.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Summary of deactivated stocks.</returns>
    /// <response code="200">Selected stocks deactivated successfully.</response>
    /// <response code="400">Invalid ticker selection or operation failure.</response>
    [HttpPost("confirm")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(ApiHttpResponse<ConfirmRemovalsResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<ConfirmRemovalsResultDto>>> ConfirmRemovals(
        [FromBody] RemovalCandidatesSelectionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new ConfirmStockRemovalsCommand(request?.Tickers, request?.Reason),
            cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Confirm removals failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        return Ok(new ApiHttpResponse<ConfirmRemovalsResultDto>(
            Message: "Selected stocks deactivated successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }

    /// <summary>
    /// Re-scrapes only the explicitly checked stocks and commits their refreshed data.
    /// </summary>
    /// <param name="request">Selected tickers to refresh.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Summary of the targeted stock refresh run.</returns>
    /// <response code="200">Selected stocks refreshed successfully.</response>
    /// <response code="400">No tickers supplied or refresh failed.</response>
    [HttpPost("refresh")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(ApiHttpResponse<RefreshSelectedStocksResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<RefreshSelectedStocksResult>>> RefreshSelected(
        [FromBody] RemovalCandidatesSelectionRequest request,
        CancellationToken cancellationToken)
    {
        var tickers = (request?.Tickers ?? new List<string>())
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Select(t => t.Trim().ToUpperInvariant())
            .Distinct()
            .ToList();

        if (tickers.Count == 0)
        {
            _logger.LogWarning(
                "Refresh selected stocks failed: empty tickers | TraceId={TraceId}",
                HttpContext.TraceIdentifier);

            return BadRequest(new ApiErrorResponse("No tickers supplied.", HttpContext.TraceIdentifier));
        }

        var result = await _mediator.Send(
            new RefreshSelectedStocksCommand(tickers, "Manual-ChecklistRefresh"),
            cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Refresh selected stocks failed | Count={Count} | Reason={Reason} | TraceId={TraceId}",
                tickers.Count,
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        return Ok(new ApiHttpResponse<RefreshSelectedStocksResult>(
            Message: "Selected stocks refreshed successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }

    /// <summary>
    /// Reactivates previously deactivated stocks (IsActive = true).
    /// </summary>
    /// <param name="request">Selected tickers to reactivate.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Summary of reactivated stocks.</returns>
    /// <response code="200">Selected stocks reactivated successfully.</response>
    /// <response code="400">Invalid ticker selection or operation failure.</response>
    [HttpPost("reactivate")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(ApiHttpResponse<ReactivateSelectedResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<ReactivateSelectedResultDto>>> ReactivateSelected(
        [FromBody] RemovalCandidatesSelectionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new ReactivateStocksCommand(request?.Tickers),
            cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Reactivate selected stocks failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        return Ok(new ApiHttpResponse<ReactivateSelectedResultDto>(
            Message: "Selected stocks reactivated successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }
}
