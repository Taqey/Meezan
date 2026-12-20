using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Features.Shariah.Commands.UpsertAdminShariahOpinion;
using Meezan.Application.Features.Shariah.Queries.GetAdminShariahOpinions;
using Meezan.WebApi.Common;
using Meezan.WebApi.Contracts.AdminShariahOpinions;
using Meezan.WebApi.Contracts.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Admin;

/// <summary>
/// Provides admin endpoints for viewing and updating per-source Shariah compliance opinions on stocks.
/// </summary>
[ApiController]
[Route("api/admin/shariah")]
[Authorize(Roles = "Admin")]
public class AdminShariahOpinionsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AdminShariahOpinionsController> _logger;

    public AdminShariahOpinionsController(
        IMediator mediator,
        ILogger<AdminShariahOpinionsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Returns all recorded Shariah board opinions for the specified stock ticker.
    /// </summary>
    /// <param name="ticker">Stock ticker symbol.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Shariah opinions response for the stock.</returns>
    /// <response code="200">Opinions retrieved successfully.</response>
    /// <response code="404">Stock not found.</response>
    [HttpGet("{ticker}/opinions")]
    [ProducesResponseType(typeof(ApiHttpResponse<AdminShariahOpinionsResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<AdminShariahOpinionsResponse>>> GetOpinions(
        string ticker,
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetAdminShariahOpinionsQuery(ticker), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get admin Shariah opinions failed | Ticker={Ticker} | Reason={Reason} | TraceId={TraceId}",
                ticker,
                result.Message,
                traceId);

            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<AdminShariahOpinionsResponse>(
            Message: "Shariah opinions retrieved successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Creates or updates a Shariah board opinion for a specific stock ticker and source key.
    /// </summary>
    /// <param name="ticker">Stock ticker symbol.</param>
    /// <param name="request">Opinion upsert payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The created or updated Shariah opinion item.</returns>
    /// <response code="200">Opinion saved successfully.</response>
    /// <response code="400">Invalid opinion payload.</response>
    /// <response code="404">Stock not found.</response>
    [HttpPut("{ticker}/opinions")]
    [ProducesResponseType(typeof(ApiHttpResponse<AdminShariahOpinionItem>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<AdminShariahOpinionItem>>> UpsertOpinion(
        string ticker,
        [FromBody] UpsertOpinionRequest request,
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(
            new UpsertAdminShariahOpinionCommand(ticker, request.SourceKey, request.Status, request.Percentage, request.Note),
            ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Upsert admin Shariah opinion failed | Ticker={Ticker} | SourceKey={SourceKey} | Reason={Reason} | TraceId={TraceId}",
                ticker,
                request.SourceKey,
                result.Message,
                traceId);

            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<AdminShariahOpinionItem>(
            Message: "Shariah opinion saved successfully",
            TraceId: traceId,
            Data: result.Data));
    }
}
