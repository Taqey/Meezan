using MediatR;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Features.Market.Commands.RefreshMarketSnapshots;
using Meezan.Application.Features.Market.DTOs;
using Meezan.Application.Features.Market.Queries.GetMarketSnapshots;
using Meezan.WebApi.Common;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Meezan.WebApi.Controllers.Public;

/// <summary>
/// Provides published market snapshot quotes for indices and sectors, and triggers on-demand snapshot refreshes.
/// </summary>
[ApiController]
[Route("api/market-snapshots")]
public class MarketSnapshotsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<MarketSnapshotsController> _logger;

    public MarketSnapshotsController(
        IMediator mediator,
        ILogger<MarketSnapshotsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Returns the latest-good published quotes (Mubasher) for indices and sectors.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated list of published market snapshots.</returns>
    /// <response code="200">Market snapshots retrieved successfully.</response>
    /// <response code="400">Failed to retrieve market snapshots.</response>
    [HttpGet]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead60Policy)]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<MarketSnapshotDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<MarketSnapshotDto>>>> GetAll(
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetMarketSnapshotsQuery(), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get market snapshots failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        var items = result.Data ?? new List<MarketSnapshotDto>();
        var data = new PaginationDto<MarketSnapshotDto>
        {
            TotalItems = items.Count,
            TotalPages = items.Count == 0 ? 0 : 1,
            Items = items
        };

        if (items.Count == 0)
        {
            _logger.LogWarning(
                "Get market snapshots returned empty | TraceId={TraceId}",
                HttpContext.TraceIdentifier);

            return Ok(new ApiHttpResponse<PaginationDto<MarketSnapshotDto>>(
                Message: "No market snapshots found",
                TraceId: HttpContext.TraceIdentifier,
                Data: data));
        }

        return Ok(new ApiHttpResponse<PaginationDto<MarketSnapshotDto>>(
            Message: "Market snapshots retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: data));
    }

    /// <summary>
    /// Triggers a market snapshots refresh on demand (same job the scheduler runs).
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Summary of the refresh run.</returns>
    /// <response code="200">Market snapshots refreshed successfully.</response>
    /// <response code="400">Failed to refresh market snapshots.</response>
    /// <response code="409">A snapshot refresh is already running.</response>
    [HttpPost("refresh")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(ApiHttpResponse<RefreshMarketSnapshotsResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiHttpResponse<RefreshMarketSnapshotsResultDto>>> Refresh(
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new RefreshMarketSnapshotsCommand(), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Refresh market snapshots failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        return Ok(new ApiHttpResponse<RefreshMarketSnapshotsResultDto>(
            Message: "Market snapshots refreshed successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }
}
