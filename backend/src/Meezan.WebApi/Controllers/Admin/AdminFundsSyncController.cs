using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Features.Funds.Sync.Commands.BackfillFundLogos;
using Meezan.Application.Features.Funds.Sync.Commands.BackfillFundPriceHistory;
using Meezan.Application.Features.Funds.Sync.Commands.RunFundPriceSync;
using Meezan.Application.Features.Funds.Sync.Commands.RunFundSync;
using Meezan.Application.Features.Funds.Sync.Commands.UpdateSyncSettings;
using Meezan.Application.Features.Funds.Sync.Dtos;
using Meezan.Application.Features.Funds.Sync.Queries.GetFundSyncStatus;
using Meezan.Application.Features.Funds.Sync.Queries.GetLatestSyncRun;
using Meezan.Application.Features.Funds.Sync.Queries.GetSyncHistory;
using Meezan.Application.Features.Funds.Sync.Queries.GetSyncRunDetails;
using Meezan.Application.Features.Funds.Sync.Queries.GetSyncSettings;
using Meezan.Domain.Entities;
using Meezan.WebApi.Common;
using Meezan.WebApi.Contracts.AdminFunds;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Admin;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/admin/funds")]
public class AdminFundsSyncController : ControllerBase
{
    private readonly ISender _sender;

    public AdminFundsSyncController(ISender sender) => _sender = sender;

    [HttpGet("sync/settings")]
    [ProducesResponseType(typeof(FundSyncSettings), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSyncSettings(CancellationToken cancellationToken = default)
        => (await _sender.Send(new GetSyncSettingsQuery(), cancellationToken)).ToActionResult();

    [HttpPatch("sync/settings")]
    [ProducesResponseType(typeof(FundSyncSettings), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateSyncSettings([FromBody] FundSyncSettingsUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var cmd = new UpdateSyncSettingsCommand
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
        return (await _sender.Send(cmd, cancellationToken)).ToActionResult();
    }

    [HttpGet("sync/status")]
    [ProducesResponseType(typeof(FundSyncStatusDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSyncStatus(CancellationToken cancellationToken = default)
        => (await _sender.Send(new GetFundSyncStatusQuery(), cancellationToken)).ToActionResult();

    [HttpGet("sync/latest")]
    [ProducesResponseType(typeof(FundSyncLog), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLatestSyncRun(CancellationToken cancellationToken = default)
    {
        var result = await _sender.Send(new GetLatestSyncRunQuery(), cancellationToken);
        if (result.IsSuccess && result.Value == null) return NotFound();
        return result.ToActionResult();
    }

    [HttpGet("sync/history")]
    [ProducesResponseType(typeof(SyncHistoryResultDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSyncHistory([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
        => (await _sender.Send(new GetSyncHistoryQuery(page, pageSize), cancellationToken)).ToActionResult();

    [HttpGet("sync/{id:int}/details")]
    [ProducesResponseType(typeof(List<FundSyncLogDetail>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSyncRunDetails(int id, CancellationToken cancellationToken = default)
        => (await _sender.Send(new GetSyncRunDetailsQuery(id), cancellationToken)).ToActionResult();

    [HttpPost("sync/run")]
    [ProducesResponseType(typeof(FundSyncLog), StatusCodes.Status200OK)]
    public async Task<IActionResult> RunSyncNow(CancellationToken cancellationToken = default)
        => (await _sender.Send(new RunFundSyncCommand("Manual"), cancellationToken)).ToActionResult();

    [HttpPost("sync/prices")]
    [ProducesResponseType(typeof(FundPriceSyncResultDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> RunPriceSyncNow(CancellationToken cancellationToken = default)
        => (await _sender.Send(new RunFundPriceSyncCommand("Manual"), cancellationToken)).ToActionResult();

    [HttpPost("sync/check-new")]
    [ProducesResponseType(typeof(CheckNewFundsResultDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> CheckNewFunds(
        [FromServices] IFundCatalogSyncService syncService,
        CancellationToken cancellationToken = default)
    {
        var triggeredBy = User?.Identity?.Name ?? "Manual";
        return Ok(await syncService.CheckNewFundsAsync(triggeredBy, cancellationToken));
    }

    [HttpPost("prices/backfill")]
    [ProducesResponseType(typeof(FundPriceHistoryBackfillResultDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> BackfillPrices(
        [FromQuery] bool dryRun = true,
        [FromQuery] int? fundId = null,
        CancellationToken cancellationToken = default)
        => (await _sender.Send(new BackfillFundPriceHistoryCommand(dryRun, fundId), cancellationToken)).ToActionResult();

    [HttpPost("logos/backfill")]
    [ProducesResponseType(typeof(BackfillFundLogosResultDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> BackfillLogos(CancellationToken cancellationToken = default)
        => (await _sender.Send(new BackfillFundLogosCommand(), cancellationToken)).ToActionResult();

    [HttpPost("funds/{id:int}/fetch-missing-prices")]
    [ProducesResponseType(typeof(FetchFundMissingPricesResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(FetchFundMissingPricesResultDto), StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> FetchMissingPricesForFund(int id, CancellationToken cancellationToken = default)
    {
        var triggeredBy = User?.Identity?.Name ?? "Admin";
        return (await _sender.Send(new FetchFundMissingPricesCommand(id, triggeredBy), cancellationToken)).ToActionResult();
    }
}
