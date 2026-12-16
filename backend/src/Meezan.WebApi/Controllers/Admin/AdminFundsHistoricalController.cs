using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Features.Funds.Sync.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Admin;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/admin/funds")]
public class AdminFundsHistoricalController : ControllerBase
{
    private readonly IFundSyncService _syncService;

    public AdminFundsHistoricalController(IFundSyncService syncService) => _syncService = syncService;

    [HttpGet("sync/historical/preview")]
    [ProducesResponseType(typeof(HistoricalDataPreviewResultDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> PreviewHistorical(
        [FromQuery] int? fundId = null,
        CancellationToken cancellationToken = default)
        => Ok(await _syncService.PreviewHistoricalDataAsync(fundId, cancellationToken));

    [HttpPost("sync/historical/commit")]
    [ProducesResponseType(typeof(HistoricalDataCommitResultDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> CommitHistorical(
        [FromQuery] int? fundId = null,
        [FromQuery] bool overwriteDifferent = false,
        CancellationToken cancellationToken = default)
        => Ok(await _syncService.CommitHistoricalDataAsync(fundId, overwriteDifferent, cancellationToken));

    [HttpGet("funds/{fundId:int}/compare-chart")]
    [ProducesResponseType(typeof(FundCompareChartDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFundCompareChart(
        int fundId,
        [FromQuery] string timeframe = "1Y",
        CancellationToken cancellationToken = default)
        => Ok(await _syncService.GetFundCompareChartAsync(fundId, timeframe, cancellationToken));
}
