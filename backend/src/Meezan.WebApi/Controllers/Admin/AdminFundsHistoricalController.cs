using MediatR;
using Meezan.Application.Features.Funds.Sync.Commands.CommitFundHistoricalData;
using Meezan.Application.Features.Funds.Sync.Dtos;
using Meezan.Application.Features.Funds.Details.Queries.GetFundCompareChart;
using Meezan.Application.Features.Funds.Sync.Queries.PreviewFundHistoricalData;
using Meezan.WebApi.Contracts.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Admin;

/// <summary>
/// Provides admin endpoints for previewing and committing historical fund NAV imports and compare charts.
/// </summary>
[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/admin/funds")]
public class AdminFundsHistoricalController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AdminFundsHistoricalController> _logger;

    public AdminFundsHistoricalController(
        IMediator mediator,
        ILogger<AdminFundsHistoricalController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Previews historical price diffs before committing an import.
    /// </summary>
    /// <param name="fundId">Optional fund ID filter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Historical import preview summary.</returns>
    /// <response code="200">Historical data preview generated successfully.</response>
    [HttpGet("sync/historical/preview")]
    [ProducesResponseType(typeof(ApiHttpResponse<HistoricalDataPreviewResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<HistoricalDataPreviewResultDto>>> PreviewHistorical(
        [FromQuery] int? fundId = null,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        _logger.LogInformation("Admin previewed historical fund data | FundId={FundId} | TraceId={TraceId}", fundId, traceId);
        var data = await _mediator.Send(new PreviewFundHistoricalDataQuery(fundId), cancellationToken);

        return Ok(new ApiHttpResponse<HistoricalDataPreviewResultDto>(
            Message: "Historical data preview retrieved successfully",
            TraceId: traceId,
            Data: data));
    }

    /// <summary>
    /// Commits historical price imports into the database.
    /// </summary>
    /// <param name="fundId">Optional fund ID filter.</param>
    /// <param name="overwriteDifferent">Whether to overwrite conflicting existing NAV points.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Historical import commit summary.</returns>
    /// <response code="200">Historical data committed successfully.</response>
    [HttpPost("sync/historical/commit")]
    [ProducesResponseType(typeof(ApiHttpResponse<HistoricalDataCommitResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<HistoricalDataCommitResultDto>>> CommitHistorical(
        [FromQuery] int? fundId = null,
        [FromQuery] bool overwriteDifferent = false,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        _logger.LogInformation(
            "Admin committed historical fund data | FundId={FundId} | Overwrite={Overwrite} | TraceId={TraceId}",
            fundId,
            overwriteDifferent,
            traceId);
        var data = await _mediator.Send(new CommitFundHistoricalDataCommand(fundId, overwriteDifferent), cancellationToken);

        return Ok(new ApiHttpResponse<HistoricalDataCommitResultDto>(
            Message: "Historical data committed successfully",
            TraceId: traceId,
            Data: data));
    }

    /// <summary>
    /// Returns comparison chart series for a specific fund over the requested timeframe.
    /// </summary>
    /// <param name="fundId">Fund integer identifier.</param>
    /// <param name="timeframe">Timeframe window (defaults to 1Y).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Fund comparison chart payload.</returns>
    /// <response code="200">Fund compare chart retrieved successfully.</response>
    [HttpGet("funds/{fundId:int}/compare-chart")]
    [ProducesResponseType(typeof(ApiHttpResponse<FundCompareChartDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<FundCompareChartDto>>> GetFundCompareChart(
        int fundId,
        [FromQuery] string timeframe = "1Y",
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        _logger.LogInformation(
            "Admin requested fund compare chart | FundId={FundId} | Timeframe={Timeframe} | TraceId={TraceId}",
            fundId,
            timeframe,
            traceId);
        var data = await _mediator.Send(new GetFundCompareChartQuery(fundId, timeframe), cancellationToken);

        return Ok(new ApiHttpResponse<FundCompareChartDto>(
            Message: "Fund compare chart retrieved successfully",
            TraceId: traceId,
            Data: data));
    }
}
