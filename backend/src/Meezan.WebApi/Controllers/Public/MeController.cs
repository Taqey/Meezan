using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Profile;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Features.Profile.Commands.CreateHolding;
using Meezan.Application.Features.Profile.Commands.DeleteHolding;
using Meezan.Application.Features.Profile.Commands.SaveUserProfile;
using Meezan.Application.Features.Profile.Commands.UpdateHolding;
using Meezan.Application.Features.Profile.Dtos;
using Meezan.Application.Features.Profile.Queries.GetUserHoldings;
using Meezan.Application.Features.Profile.Queries.GetUserProfile;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.Contracts.Me;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Public;

/// <summary>
/// Manages the authenticated user's financial profile, preferences, and portfolio holdings.
/// </summary>
[ApiController]
[Route("api/me")]
[Authorize]
public class MeController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<MeController> _logger;

    public MeController(
        IMediator mediator,
        ILogger<MeController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Returns the authenticated user's saved financial profile and progress.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The user's profile data.</returns>
    /// <response code="200">User profile retrieved successfully.</response>
    /// <response code="401">User is not authenticated.</response>
    [HttpGet("profile")]
    [ProducesResponseType(typeof(ApiHttpResponse<UserProfileDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<UserProfileDto>>> GetProfile(CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetUserProfileQuery(), ct);

        if (!result.IsSuccess && result.Message.StartsWith("Unauthorized:", StringComparison.Ordinal))
        {
            _logger.LogWarning("Get profile rejected: unauthenticated | TraceId={TraceId}", traceId);
            return Unauthorized(new ApiErrorResponse(result.Message["Unauthorized:".Length..].Trim(), traceId));
        }

        return Ok(new ApiHttpResponse<UserProfileDto>(
            Message: "User profile retrieved successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Saves or updates the authenticated user's financial profile, favorites, and completed lessons.
    /// </summary>
    /// <param name="req">Profile JSON payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Saved profile metadata.</returns>
    /// <response code="200">User profile saved successfully.</response>
    /// <response code="401">User is not authenticated.</response>
    [HttpPut("profile")]
    [ProducesResponseType(typeof(ApiHttpResponse<SavedProfileDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<SavedProfileDto>>> SaveProfile(
        [FromBody] SaveProfileRequest req,
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(
            new SaveUserProfileCommand(req.ProfileJson, req.FavoritesJson, req.CompletedLessonsJson),
            ct);

        if (!result.IsSuccess && result.Message.StartsWith("Unauthorized:", StringComparison.Ordinal))
        {
            _logger.LogWarning("Save profile rejected: unauthenticated | TraceId={TraceId}", traceId);
            return Unauthorized(new ApiErrorResponse(result.Message["Unauthorized:".Length..].Trim(), traceId));
        }

        return Ok(new ApiHttpResponse<SavedProfileDto>(
            Message: "User profile saved successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Returns all portfolio holdings belonging to the authenticated user.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Paginated list of user portfolio holdings.</returns>
    /// <response code="200">User holdings retrieved successfully.</response>
    /// <response code="401">User is not authenticated.</response>
    [HttpGet("holdings")]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<UserHoldingDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<UserHoldingDto>>>> GetHoldings(CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetUserHoldingsQuery(), ct);

        if (!result.IsSuccess && result.Message.StartsWith("Unauthorized:", StringComparison.Ordinal))
        {
            _logger.LogWarning("Get holdings rejected: unauthenticated | TraceId={TraceId}", traceId);
            return Unauthorized(new ApiErrorResponse(result.Message["Unauthorized:".Length..].Trim(), traceId));
        }

        if (result.Data == null || result.Data.Items.Count == 0)
        {
            _logger.LogWarning("Get holdings returned empty | TraceId={TraceId}", traceId);
            return Ok(new ApiHttpResponse<PaginationDto<UserHoldingDto>>(
                Message: "No holdings found",
                TraceId: traceId,
                Data: result.Data ?? new PaginationDto<UserHoldingDto>()));
        }

        return Ok(new ApiHttpResponse<PaginationDto<UserHoldingDto>>(
            Message: "User holdings retrieved successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Creates a new portfolio holding for the authenticated user.
    /// </summary>
    /// <param name="req">Holding details payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The created portfolio holding.</returns>
    /// <response code="200">Holding created successfully.</response>
    /// <response code="400">Invalid holding payload.</response>
    /// <response code="401">User is not authenticated.</response>
    [HttpPost("holdings")]
    [ProducesResponseType(typeof(ApiHttpResponse<UserHoldingDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<UserHoldingDto>>> CreateHolding(
        [FromBody] HoldingRequest req,
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(
            new CreateHoldingCommand(req.Bucket, req.AssetName, req.CurrentValueEgp, req.Notes),
            ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Create holding failed | Reason={Reason} | TraceId={TraceId}", result.Message, traceId);

            if (result.Message.StartsWith("Unauthorized:", StringComparison.Ordinal))
                return Unauthorized(new ApiErrorResponse(result.Message["Unauthorized:".Length..].Trim(), traceId));

            return BadRequest(new ApiErrorResponse(result.Message, traceId));
        }

        return Ok(new ApiHttpResponse<UserHoldingDto>(
            Message: "Holding created successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Updates an existing portfolio holding owned by the authenticated user.
    /// </summary>
    /// <param name="id">Holding integer identifier.</param>
    /// <param name="req">Updated holding details payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The updated portfolio holding.</returns>
    /// <response code="200">Holding updated successfully.</response>
    /// <response code="400">Invalid holding payload.</response>
    /// <response code="401">User is not authenticated.</response>
    /// <response code="404">Holding not found for the authenticated user.</response>
    [HttpPut("holdings/{id:int}")]
    [ProducesResponseType(typeof(ApiHttpResponse<UserHoldingDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<UserHoldingDto>>> UpdateHolding(
        int id,
        [FromBody] HoldingRequest req,
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(
            new UpdateHoldingCommand(id, req.Bucket, req.AssetName, req.CurrentValueEgp, req.Notes),
            ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Update holding failed | HoldingId={HoldingId} | Reason={Reason} | TraceId={TraceId}",
                id,
                result.Message,
                traceId);

            if (result.Message.StartsWith("Unauthorized:", StringComparison.Ordinal))
                return Unauthorized(new ApiErrorResponse(result.Message["Unauthorized:".Length..].Trim(), traceId));

            if (result.Message.StartsWith("NotFound:", StringComparison.Ordinal))
                return NotFound(new ApiErrorResponse(result.Message["NotFound:".Length..].Trim(), traceId));

            return BadRequest(new ApiErrorResponse(result.Message.Replace("Validation:", string.Empty), traceId));
        }

        return Ok(new ApiHttpResponse<UserHoldingDto>(
            Message: "Holding updated successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Deletes a portfolio holding owned by the authenticated user.
    /// </summary>
    /// <param name="id">Holding integer identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Deletion confirmation message.</returns>
    /// <response code="200">Holding deleted successfully.</response>
    /// <response code="401">User is not authenticated.</response>
    /// <response code="404">Holding not found for the authenticated user.</response>
    [HttpDelete("holdings/{id:int}")]
    [ProducesResponseType(typeof(ApiHttpMessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> DeleteHolding(int id, CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new DeleteHoldingCommand(id), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Delete holding failed | HoldingId={HoldingId} | Reason={Reason} | TraceId={TraceId}",
                id,
                result.Message,
                traceId);

            if (result.Message.StartsWith("Unauthorized:", StringComparison.Ordinal))
                return Unauthorized(new ApiErrorResponse(result.Message["Unauthorized:".Length..].Trim(), traceId));

            return NotFound(new ApiErrorResponse(
                string.IsNullOrWhiteSpace(result.Message) ? "Holding not found." : result.Message,
                traceId));
        }

        return Ok(new ApiHttpMessageResponse(
            Message: "Holding deleted successfully",
            TraceId: traceId));
    }
}
