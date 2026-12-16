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
    private readonly IFundHistoricalImportService _historicalImport;
    private readonly IFundCompareChartService _compareChart;

    public AdminFundsHistoricalController(IFundHistoricalImportService historicalImport, IFundCompareChartService compareChart)
    {
        _historicalImport = historicalImport;
        _compareChart = compareChart;
    }

    [HttpGet("sync/historical/preview")]
    [ProducesResponseType(typeof(HistoricalDataPreviewResultDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> PreviewHistorical(
        [FromQuery] int? fundId = null,
        CancellationToken cancellationToken = default)
        => Ok(await _historicalImport.PreviewHistoricalDataAsync(fundId, cancellationToken));

    [HttpPost("sync/historical/commit")]
    [ProducesResponseType(typeof(HistoricalDataCommitResultDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> CommitHistorical(
        [FromQuery] int? fundId = null,
        [FromQuery] bool overwriteDifferent = false,
        CancellationToken cancellationToken = default)
        => Ok(await _historicalImport.CommitHistoricalDataAsync(fundId, overwriteDifferent, cancellationToken));

    [HttpGet("funds/{fundId:int}/compare-chart")]
    [ProducesResponseType(typeof(FundCompareChartDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFundCompareChart(
        int fundId,
        [FromQuery] string timeframe = "1Y",
        CancellationToken cancellationToken = default)
        => Ok(await _compareChart.GetFundCompareChartAsync(fundId, timeframe, cancellationToken));
}
