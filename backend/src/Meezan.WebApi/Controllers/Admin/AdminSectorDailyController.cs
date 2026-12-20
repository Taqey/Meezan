using MediatR;
using Meezan.Application.Features.Sectors.Daily.Commands.RecalculateSectorDailyToday;
using Meezan.Application.Features.Sectors.Daily.Commands.RecomputeSectorDailyRange;
using Meezan.Application.Features.Sectors.Daily.Commands.UpdateSectorDailyConfig;
using Meezan.Application.Features.Sectors.Daily.Dtos;
using Meezan.Application.Features.Sectors.Daily.Queries.GetSectorDailyStatus;
using Meezan.WebApi.Contracts.AdminSectorDaily;
using Meezan.WebApi.Contracts.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Admin;

/// <summary>
/// Provides admin endpoints for inspecting, recalculating, and configuring daily sector performance calculations.
/// </summary>
[ApiController]
[Route("api/admin/sector-daily")]
[Authorize(Roles = "Admin")]
public class AdminSectorDailyController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AdminSectorDailyController> _logger;

    public AdminSectorDailyController(
        IMediator mediator,
        ILogger<AdminSectorDailyController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Gets the current status, settings, and latest calculated values for all sectors.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Current daily sector calculation status and rows.</returns>
    /// <response code="200">Sector daily status retrieved successfully.</response>
    [HttpGet("status")]
    [ProducesResponseType(typeof(ApiHttpResponse<SectorDailyStatusDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<SectorDailyStatusDto>>> GetStatus(CancellationToken cancellationToken)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetSectorDailyStatusQuery(), cancellationToken);

        return Ok(new ApiHttpResponse<SectorDailyStatusDto>(
            Message: "Sector daily status retrieved successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Triggers immediate recalculation of all sectors for the latest trading date.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Summary of recalculated sector rows.</returns>
    /// <response code="200">Daily sector values recalculated successfully.</response>
    [HttpPost("recalculate-today")]
    [ProducesResponseType(typeof(ApiHttpResponse<RecalculateSectorDailyResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<RecalculateSectorDailyResultDto>>> RecalculateToday(
        CancellationToken cancellationToken)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        _logger.LogInformation("Admin requested immediate recalculation of daily sector changes | TraceId={TraceId}", traceId);
        var result = await _mediator.Send(new RecalculateSectorDailyTodayCommand(), cancellationToken);

        return Ok(new ApiHttpResponse<RecalculateSectorDailyResultDto>(
            Message: "Daily sector values recalculated successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Recomputes a date range (up to 31 days) using historical snapshots.
    /// </summary>
    /// <param name="request">Start and end dates for recomputation.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Summary of processed days and recomputed rows.</returns>
    /// <response code="200">Date range recomputed successfully.</response>
    /// <response code="400">Invalid date range provided.</response>
    [HttpPost("recompute-range")]
    [ProducesResponseType(typeof(ApiHttpResponse<RecomputeSectorDailyRangeResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<RecomputeSectorDailyRangeResultDto>>> RecomputeRange(
        [FromBody] RecomputeRangeRequest request,
        CancellationToken cancellationToken)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(
            new RecomputeSectorDailyRangeCommand(request.FromDate, request.ToDate),
            cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Recompute sector daily range failed | From={From} | To={To} | Reason={Reason} | TraceId={TraceId}",
                request.FromDate,
                request.ToDate,
                result.Message,
                traceId);

            return BadRequest(new ApiErrorResponse(result.Message, traceId));
        }

        return Ok(new ApiHttpResponse<RecomputeSectorDailyRangeResultDto>(
            Message: "Sector daily range recomputed successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Updates USD/EGP rate, weighting method, or external sector pull configuration.
    /// </summary>
    /// <param name="request">Updated sector daily configuration values.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Updated configuration and recalculation status.</returns>
    /// <response code="200">Configuration updated successfully.</response>
    [HttpPut("config")]
    [ProducesResponseType(typeof(ApiHttpResponse<UpdateSectorDailyConfigResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<UpdateSectorDailyConfigResultDto>>> UpdateConfig(
        [FromBody] UpdateSectorDailyConfigRequest request,
        CancellationToken cancellationToken)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(
            new UpdateSectorDailyConfigCommand(
                request.UsdEgpRate,
                request.WeightingMethod,
                request.ExternalSectorPullEnabled),
            cancellationToken);

        return Ok(new ApiHttpResponse<UpdateSectorDailyConfigResultDto>(
            Message: "Sector daily configuration updated successfully",
            TraceId: traceId,
            Data: result.Data));
    }
}
