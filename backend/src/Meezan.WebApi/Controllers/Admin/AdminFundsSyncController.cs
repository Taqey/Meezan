using MediatR;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Features.Funds.Sync.Commands.BackfillFundLogos;
using Meezan.Application.Features.Funds.Sync.Commands.BackfillFundPriceHistory;
using Meezan.Application.Features.Funds.Sync.Commands.CheckNewFunds;
using Meezan.Application.Features.Funds.Sync.Commands.RunFundPriceSync;
using Meezan.Application.Features.Funds.Sync.Commands.RunFundSync;
using Meezan.Application.Features.Funds.Sync.Commands.UpdateFundSyncSettings;
using Meezan.Application.Features.Funds.Sync.Dtos;
using Meezan.Application.Features.Funds.Sync.Queries.GetFundSyncStatus;
using Meezan.Application.Features.Funds.Sync.Queries.GetLatestFundSyncRun;
using Meezan.Application.Features.Funds.Sync.Queries.GetFundSyncHistory;
using Meezan.Application.Features.Funds.Sync.Queries.GetFundSyncRunDetails;
using Meezan.Application.Features.Funds.Sync.Queries.GetFundSyncSettings;
using Meezan.Domain.Entities;
using Meezan.WebApi.Common;
using Meezan.WebApi.Contracts.AdminFunds;
using Meezan.WebApi.Contracts.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Admin;

/// <summary>
/// Provides admin endpoints for configuring, triggering, monitoring, and backfilling mutual fund synchronization jobs.
/// </summary>
[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/admin/funds")]
public class AdminFundsSyncController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AdminFundsSyncController> _logger;

    public AdminFundsSyncController(
        IMediator mediator,
        ILogger<AdminFundsSyncController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Returns current fund synchronization settings.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Current fund sync settings.</returns>
    /// <response code="200">Sync settings retrieved successfully.</response>
    [HttpGet("sync/settings")]
    [ProducesResponseType(typeof(ApiHttpResponse<FundSyncSettings>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<FundSyncSettings>>> GetSyncSettings(CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetFundSyncSettingsQuery(), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Get sync settings failed | Reason={Reason} | TraceId={TraceId}", result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<FundSyncSettings>("Sync settings retrieved successfully", traceId, result.Data));
    }

    /// <summary>
    /// Updates fund synchronization scheduling and retry settings.
    /// </summary>
    /// <param name="request">Updated fund sync settings payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Updated fund sync settings.</returns>
    /// <response code="200">Sync settings updated successfully.</response>
    [HttpPatch("sync/settings")]
    [ProducesResponseType(typeof(ApiHttpResponse<FundSyncSettings>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<FundSyncSettings>>> UpdateSyncSettings(
        [FromBody] FundSyncSettingsUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var cmd = new UpdateFundSyncSettingsCommand
        {
            IsEnabled = request.IsEnabled,
            RunTimeCairo = request.RunTimeCairo,
            PreventOverlap = request.PreventOverlap,
            RequestDelaySeconds = request.RequestDelaySeconds,
            MaxRetries = request.MaxRetries,
            RetryBackoffSeconds = request.RetryBackoffSeconds,
            AutoIndexFundTypeEnabled = request.AutoIndexFundTypeEnabled,
            AutoClassificationEnabled = request.AutoClassificationEnabled,
            FullSyncScheduleEnabled = request.FullSyncScheduleEnabled,
            FullSyncRunTimeCairo = request.FullSyncRunTimeCairo
        };
        var result = await _mediator.Send(cmd, cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Update sync settings failed | Reason={Reason} | TraceId={TraceId}", result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<FundSyncSettings>("Sync settings updated successfully", traceId, result.Data));
    }

    /// <summary>
    /// Returns live fund synchronization status metrics.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Current fund sync status summary.</returns>
    /// <response code="200">Sync status retrieved successfully.</response>
    [HttpGet("sync/status")]
    [ProducesResponseType(typeof(ApiHttpResponse<FundSyncStatusDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<FundSyncStatusDto>>> GetSyncStatus(CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetFundSyncStatusQuery(), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Get sync status failed | Reason={Reason} | TraceId={TraceId}", result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<FundSyncStatusDto>("Sync status retrieved successfully", traceId, result.Data));
    }

    /// <summary>
    /// Returns the most recent fund synchronization log entry.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Latest sync run log.</returns>
    /// <response code="200">Latest sync run retrieved successfully.</response>
    /// <response code="404">No sync runs found.</response>
    [HttpGet("sync/latest")]
    [ProducesResponseType(typeof(ApiHttpResponse<FundSyncLog>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<FundSyncLog>>> GetLatestSyncRun(CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetLatestFundSyncRunQuery(), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Get latest sync run failed | Reason={Reason} | TraceId={TraceId}", result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        if (result.Data == null)
        {
            _logger.LogWarning("Get latest sync run returned empty | TraceId={TraceId}", traceId);
            return NotFound(new ApiErrorResponse("No sync runs found.", traceId));
        }

        return Ok(new ApiHttpResponse<FundSyncLog>("Latest sync run retrieved successfully", traceId, result.Data));
    }

    /// <summary>
    /// Returns paginated history of past fund synchronization runs.
    /// </summary>
    /// <param name="page">Page number (defaults to 1).</param>
    /// <param name="pageSize">Items per page (defaults to 20).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated sync history summary.</returns>
    /// <response code="200">Sync history retrieved successfully.</response>
    [HttpGet("sync/history")]
    [ProducesResponseType(typeof(ApiHttpResponse<SyncHistoryResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<SyncHistoryResultDto>>> GetSyncHistory(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetFundSyncHistoryQuery(page, pageSize), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Get sync history failed | Reason={Reason} | TraceId={TraceId}", result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<SyncHistoryResultDto>("Sync history retrieved successfully", traceId, result.Data));
    }

    /// <summary>
    /// Returns detailed per-fund log entries for a specific synchronization run.
    /// </summary>
    /// <param name="id">Sync log identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated list of sync log detail rows.</returns>
    /// <response code="200">Sync run details retrieved successfully.</response>
    [HttpGet("sync/{id:int}/details")]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<FundSyncLogDetail>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<FundSyncLogDetail>>>> GetSyncRunDetails(
        int id,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetFundSyncRunDetailsQuery(id), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Get sync run details failed | SyncLogId={Id} | Reason={Reason} | TraceId={TraceId}", id, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        var items = result.Data ?? new List<FundSyncLogDetail>();
        return Ok(new ApiHttpResponse<PaginationDto<FundSyncLogDetail>>(
            Message: items.Count == 0 ? "No sync run details found" : "Sync run details retrieved successfully",
            TraceId: traceId,
            Data: new PaginationDto<FundSyncLogDetail>
            {
                TotalItems = items.Count,
                TotalPages = items.Count == 0 ? 0 : 1,
                Items = items
            }));
    }

    /// <summary>
    /// Triggers a full fund catalog synchronization run immediately.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Created sync log entry.</returns>
    /// <response code="200">Fund sync run completed successfully.</response>
    [HttpPost("sync/run")]
    [ProducesResponseType(typeof(ApiHttpResponse<FundSyncLog>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<FundSyncLog>>> RunSyncNow(CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        _logger.LogInformation("Admin triggered full fund sync | TraceId={TraceId}", traceId);
        var result = await _mediator.Send(new RunFundSyncCommand("Manual"), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Run fund sync failed | Reason={Reason} | TraceId={TraceId}", result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<FundSyncLog>("Fund sync completed successfully", traceId, result.Data));
    }

    /// <summary>
    /// Triggers a fund NAV price synchronization run immediately.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Price sync run result summary.</returns>
    /// <response code="200">Fund price sync completed successfully.</response>
    [HttpPost("sync/prices")]
    [ProducesResponseType(typeof(ApiHttpResponse<FundPriceSyncResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<FundPriceSyncResultDto>>> RunPriceSyncNow(CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        _logger.LogInformation("Admin triggered fund price sync | TraceId={TraceId}", traceId);
        var result = await _mediator.Send(new RunFundPriceSyncCommand("Manual"), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Run fund price sync failed | Reason={Reason} | TraceId={TraceId}", result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<FundPriceSyncResultDto>("Fund price sync completed successfully", traceId, result.Data));
    }

    /// <summary>
    /// Checks upstream sources for newly listed funds not yet present in the catalog.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Summary of discovered new funds.</returns>
    /// <response code="200">New funds check completed successfully.</response>
    [HttpPost("sync/check-new")]
    [ProducesResponseType(typeof(ApiHttpResponse<CheckNewFundsResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<CheckNewFundsResultDto>>> CheckNewFunds(
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var triggeredBy = User?.Identity?.Name ?? "Manual";
        _logger.LogInformation("Admin checked for new funds | TriggeredBy={TriggeredBy} | TraceId={TraceId}", triggeredBy, traceId);
        var data = await _mediator.Send(new CheckNewFundsCommand(triggeredBy), cancellationToken);

        return Ok(new ApiHttpResponse<CheckNewFundsResultDto>("New funds check completed successfully", traceId, data));
    }

    /// <summary>
    /// Backfills missing historical NAV price series for one or all funds.
    /// </summary>
    /// <param name="dryRun">If true, computes backfill changes without persisting them.</param>
    /// <param name="fundId">Optional single fund ID filter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Backfill summary result.</returns>
    /// <response code="200">Price history backfill completed successfully.</response>
    [HttpPost("prices/backfill")]
    [ProducesResponseType(typeof(ApiHttpResponse<FundPriceHistoryBackfillResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<FundPriceHistoryBackfillResultDto>>> BackfillPrices(
        [FromQuery] bool dryRun = true,
        [FromQuery] int? fundId = null,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new BackfillFundPriceHistoryCommand(dryRun, fundId), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Backfill fund prices failed | DryRun={DryRun} | FundId={FundId} | Reason={Reason} | TraceId={TraceId}", dryRun, fundId, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<FundPriceHistoryBackfillResultDto>("Price backfill completed successfully", traceId, result.Data));
    }

    /// <summary>
    /// Backfills missing logo assets for catalog funds.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Logo backfill summary result.</returns>
    /// <response code="200">Logo backfill completed successfully.</response>
    [HttpPost("logos/backfill")]
    [ProducesResponseType(typeof(ApiHttpResponse<BackfillFundLogosResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<BackfillFundLogosResultDto>>> BackfillLogos(CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new BackfillFundLogosCommand(), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Backfill fund logos failed | Reason={Reason} | TraceId={TraceId}", result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<BackfillFundLogosResultDto>("Logo backfill completed successfully", traceId, result.Data));
    }

    /// <summary>
    /// Fetches missing historical prices for a single fund.
    /// </summary>
    /// <param name="id">Fund integer identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Missing prices fetch result summary.</returns>
    /// <response code="200">Missing prices fetched successfully.</response>
    /// <response code="404">Fund not found.</response>
    /// <response code="409">A price fetch for this fund is already running.</response>
    [HttpPost("funds/{id:int}/fetch-missing-prices")]
    [ProducesResponseType(typeof(ApiHttpResponse<FetchFundMissingPricesResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiHttpResponse<FetchFundMissingPricesResultDto>>> FetchMissingPricesForFund(
        int id,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var triggeredBy = User?.Identity?.Name ?? "Admin";
        var result = await _mediator.Send(new FetchFundMissingPricesCommand(id, triggeredBy), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Fetch missing prices failed | FundId={FundId} | Reason={Reason} | TraceId={TraceId}", id, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<FetchFundMissingPricesResultDto>("Missing prices fetched successfully", traceId, result.Data));
    }
}
