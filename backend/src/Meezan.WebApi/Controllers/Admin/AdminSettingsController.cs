using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Settings;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Features.Settings.Commands.DeleteSetting;
using Meezan.Application.Features.Settings.Commands.UpsertSetting;
using Meezan.Application.Features.Settings.Queries.GetAllSettings;
using Meezan.Application.Features.Settings.Queries.GetPublicSettings;
using Meezan.Domain.Entities;
using Meezan.WebApi.Contracts.AdminSettings;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Meezan.WebApi.Controllers.Admin;

/// <summary>
/// Provides public system settings retrieval and admin CRUD endpoints for managing platform settings.
/// </summary>
[ApiController]
public class AdminSettingsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AdminSettingsController> _logger;

    public AdminSettingsController(
        IMediator mediator,
        ILogger<AdminSettingsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Returns publicly exposed system settings as a key-value dictionary.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Dictionary of public system settings.</returns>
    /// <response code="200">Public settings retrieved successfully.</response>
    [HttpGet("api/settings/public")]
    [AllowAnonymous]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead300Policy)]
    [ProducesResponseType(typeof(ApiHttpResponse<Dictionary<string, string>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<Dictionary<string, string>>>> GetPublic(CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetPublicSettingsQuery(), ct);

        return Ok(new ApiHttpResponse<Dictionary<string, string>>(
            Message: "Public settings retrieved successfully",
            TraceId: traceId,
            Data: result.Data ?? new Dictionary<string, string>()));
    }

    /// <summary>
    /// Returns all system settings for administrators.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Paginated list of system settings.</returns>
    /// <response code="200">System settings retrieved successfully.</response>
    [HttpGet("api/admin/settings")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<SystemSettingDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<SystemSettingDto>>>> GetAll(CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetAllSettingsQuery(), ct);
        var data = result.Data ?? new PaginationDto<SystemSettingDto>();

        if (data.Items.Count == 0)
        {
            _logger.LogWarning("Admin settings list returned empty | TraceId={TraceId}", traceId);
            return Ok(new ApiHttpResponse<PaginationDto<SystemSettingDto>>(
                Message: "No settings found",
                TraceId: traceId,
                Data: data));
        }

        return Ok(new ApiHttpResponse<PaginationDto<SystemSettingDto>>(
            Message: "System settings retrieved successfully",
            TraceId: traceId,
            Data: data));
    }

    /// <summary>
    /// Creates or updates a system setting entry.
    /// </summary>
    /// <param name="request">Setting key, value, and optional description.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The created or updated system setting.</returns>
    /// <response code="200">Setting saved successfully.</response>
    /// <response code="400">Invalid setting payload.</response>
    [HttpPut("api/admin/settings")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiHttpResponse<SystemSetting>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<SystemSetting>>> Upsert(
        [FromBody] UpsertSettingRequest request,
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(
            new UpsertSettingCommand(request.Key, request.Value, request.Description),
            ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Upsert setting failed | Key={Key} | Reason={Reason} | TraceId={TraceId}",
                request.Key,
                result.Message,
                traceId);

            return BadRequest(new ApiErrorResponse(result.Message, traceId));
        }

        return Ok(new ApiHttpResponse<SystemSetting>(
            Message: "Setting saved successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Deletes a system setting by its key.
    /// </summary>
    /// <param name="key">Setting key to delete.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Deletion confirmation message.</returns>
    /// <response code="200">Setting deleted successfully.</response>
    /// <response code="404">Setting key not found.</response>
    [HttpDelete("api/admin/settings/{key}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiHttpMessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> Delete(string key, CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new DeleteSettingCommand(key), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Delete setting failed | Key={Key} | Reason={Reason} | TraceId={TraceId}",
                key,
                result.Message,
                traceId);

            return NotFound(new ApiErrorResponse(
                string.IsNullOrWhiteSpace(result.Message) ? "Setting not found." : result.Message,
                traceId));
        }

        return Ok(new ApiHttpMessageResponse(
            Message: "Setting deleted successfully",
            TraceId: traceId));
    }
}
