using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Features.Shariah.Commands.ResetShariahOverride;
using Meezan.Application.Features.Shariah.Commands.SaveShariahOverrides;
using Meezan.Application.Features.Shariah.Queries.GetShariahOverrides;
using Meezan.WebApi.Common;
using Meezan.WebApi.Contracts.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Admin;

/// <summary>
/// Provides admin endpoints for reading, saving, and resetting manual Shariah compliance overrides on stocks.
/// </summary>
[ApiController]
[Route("api/admin/market-data")]
[Authorize(Roles = "Admin")]
public class AdminShariahOverridesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AdminShariahOverridesController> _logger;

    public AdminShariahOverridesController(
        IMediator mediator,
        ILogger<AdminShariahOverridesController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Returns manual Shariah override values for the specified stock ticker.
    /// </summary>
    /// <param name="ticker">Stock ticker symbol.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Current Shariah overrides DTO.</returns>
    /// <response code="200">Shariah overrides retrieved successfully.</response>
    /// <response code="404">Stock not found.</response>
    [HttpGet("{ticker}/shariah-overrides")]
    [ProducesResponseType(typeof(ApiHttpResponse<ShariahOverridesDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<ShariahOverridesDto>>> GetShariahOverrides(
        [FromRoute] string ticker,
        CancellationToken cancellationToken)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetShariahOverridesQuery(ticker), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get Shariah overrides failed | Ticker={Ticker} | Reason={Reason} | TraceId={TraceId}",
                ticker,
                result.Message,
                traceId);

            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<ShariahOverridesDto>(
            Message: "Shariah overrides retrieved successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Saves manual Shariah override fields for the specified stock ticker.
    /// </summary>
    /// <param name="ticker">Stock ticker symbol.</param>
    /// <param name="request">Override field values payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Updated Shariah overrides DTO.</returns>
    /// <response code="200">Shariah overrides saved successfully.</response>
    /// <response code="400">Invalid override payload.</response>
    /// <response code="404">Stock not found.</response>
    [HttpPatch("{ticker}/shariah-overrides")]
    [ProducesResponseType(typeof(ApiHttpResponse<ShariahOverridesDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<ShariahOverridesDto>>> SaveShariahOverrides(
        [FromRoute] string ticker,
        [FromBody] SaveShariahOverridesRequest request,
        CancellationToken cancellationToken)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new SaveShariahOverridesCommand(ticker, request), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Save Shariah overrides failed | Ticker={Ticker} | Reason={Reason} | TraceId={TraceId}",
                ticker,
                result.Message,
                traceId);

            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<ShariahOverridesDto>(
            Message: "Shariah overrides saved successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Resets a single manual Shariah override field back to its computed value.
    /// </summary>
    /// <param name="ticker">Stock ticker symbol.</param>
    /// <param name="fieldName">Override field name to reset.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Updated Shariah overrides DTO.</returns>
    /// <response code="200">Shariah override field reset successfully.</response>
    /// <response code="400">Invalid field name.</response>
    /// <response code="404">Stock not found.</response>
    [HttpDelete("{ticker}/shariah-overrides/{fieldName}")]
    [ProducesResponseType(typeof(ApiHttpResponse<ShariahOverridesDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<ShariahOverridesDto>>> ResetShariahOverride(
        [FromRoute] string ticker,
        [FromRoute] string fieldName,
        CancellationToken cancellationToken)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new ResetShariahOverrideCommand(ticker, fieldName), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Reset Shariah override failed | Ticker={Ticker} | Field={Field} | Reason={Reason} | TraceId={TraceId}",
                ticker,
                fieldName,
                result.Message,
                traceId);

            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<ShariahOverridesDto>(
            Message: "Shariah override reset successfully",
            TraceId: traceId,
            Data: result.Data));
    }
}
