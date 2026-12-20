using MediatR;
using Meezan.Application.Features.Market.DTOs;
using Meezan.Application.Features.Market.Queries.GetPublicOverview;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Meezan.WebApi.Controllers.Public;

/// <summary>
/// Unified public overview endpoint engineered for the Meezan 2.0 landing showcase.
/// Aggregates live fund, stock, and official index snapshots in a single round-trip.
/// </summary>
[ApiController]
[Route("api/public/overview")]
public class OverviewController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<OverviewController> _logger;

    public OverviewController(
        IMediator mediator,
        ILogger<OverviewController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Returns aggregated counts, top-performing funds, and market indices for the public landing page.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Public overview snapshot data.</returns>
    /// <response code="200">Overview retrieved successfully.</response>
    /// <response code="400">Failed to retrieve overview data.</response>
    [HttpGet]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead60Policy)]
    [ProducesResponseType(typeof(ApiHttpResponse<PublicOverviewDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PublicOverviewDto>>> GetOverview(
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetPublicOverviewQuery(), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get public overview failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                HttpContext.TraceIdentifier);

            return BadRequest(new ApiErrorResponse(result.Message, HttpContext.TraceIdentifier));
        }

        return Ok(new ApiHttpResponse<PublicOverviewDto>(
            Message: "Overview retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }
}
