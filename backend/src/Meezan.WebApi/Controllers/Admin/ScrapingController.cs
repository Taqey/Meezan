using MediatR;
using Meezan.Application.Features.Scraping.Commands.RunCombinedScrape;
using Meezan.Application.Features.Scraping.DTOs;
using Meezan.Application.Features.Scraping.Queries.GetScrapeStatus;
using Meezan.WebApi.Common;
using Meezan.WebApi.Contracts.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Admin;

/// <summary>
/// Provides admin endpoints for triggering combined market scraping runs and polling live scrape status.
/// </summary>
[ApiController]
[Route("api/scraping")]
[Authorize(Policy = "AdminOnly")]
public class ScrapingController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ScrapingController> _logger;

    public ScrapingController(
        IMediator mediator,
        ILogger<ScrapingController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Manually triggers a full market-data and support/resistance scrape for all stocks.
    /// </summary>
    /// <param name="bucket">Data bucket to scrape (defaults to LiveDaily).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Summary of the completed scrape run.</returns>
    /// <response code="200">Scrape run completed successfully.</response>
    /// <response code="400">Failed to execute scrape run.</response>
    [HttpPost("run")]
    [ProducesResponseType(typeof(ApiHttpResponse<RunCombinedScrapeResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<RunCombinedScrapeResult>>> RunScrape(
        [FromQuery] ScrapeDataBucket bucket = ScrapeDataBucket.LiveDaily,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new RunCombinedScrapeCommand(
                TriggeredBy: bucket == ScrapeDataBucket.LiveDaily ? "Manual-LiveDaily" : "Manual-SlowQuarterly",
                Bucket: bucket),
            cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Run scrape failed | Bucket={Bucket} | Reason={Reason} | TraceId={TraceId}",
                bucket,
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        return Ok(new ApiHttpResponse<RunCombinedScrapeResult>(
            Message: "Scrape run completed successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }

    /// <summary>
    /// Returns the live progress of an active scrape run, or a summary of the last completed run.
    /// </summary>
    /// <param name="jobKey">Optional job key filter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Current or most recent scrape status summary.</returns>
    /// <response code="200">Scrape status retrieved successfully.</response>
    /// <response code="400">Failed to retrieve scrape status.</response>
    [HttpGet("status")]
    [ProducesResponseType(typeof(ApiHttpResponse<ScrapeStatusResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<ScrapeStatusResponseDto>>> GetStatus(
        [FromQuery] string? jobKey,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetScrapeStatusQuery(jobKey), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get scrape status failed | JobKey={JobKey} | Reason={Reason} | TraceId={TraceId}",
                jobKey,
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        return Ok(new ApiHttpResponse<ScrapeStatusResponseDto>(
            Message: "Scrape status retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }
}
