using MediatR;
using Meezan.Application.Features.JobSettings.Commands.UpdateJobSetting;
using Meezan.Application.Features.JobSettings.Queries.GetJobSettings;
using Meezan.WebApi.Common;
using Meezan.WebApi.Contracts.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Admin;

/// <summary>
/// Provides admin endpoints for reading and toggling background job enabled states.
/// </summary>
[ApiController]
[Route("api/job-settings")]
[Authorize(Policy = "AdminOnly")]
public class JobSettingsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<JobSettingsController> _logger;

    public JobSettingsController(
        IMediator mediator,
        ILogger<JobSettingsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Returns a dictionary mapping each job key to its enabled state.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Dictionary of job key to enabled flag.</returns>
    /// <response code="200">Job settings retrieved successfully.</response>
    /// <response code="400">Failed to retrieve job settings.</response>
    [HttpGet]
    [ProducesResponseType(typeof(ApiHttpResponse<Dictionary<string, bool>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<Dictionary<string, bool>>>> GetAll(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetJobSettingsQuery(), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get job settings failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        return Ok(new ApiHttpResponse<Dictionary<string, bool>>(
            Message: "Job settings retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }

    /// <summary>
    /// Updates the enabled state of a background job and persists it to the database.
    /// </summary>
    /// <param name="jobKey">Unique job key identifier.</param>
    /// <param name="req">Requested enabled state payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Updated job setting details.</returns>
    /// <response code="200">Job setting updated successfully.</response>
    /// <response code="400">Failed to update job setting.</response>
    [HttpPut("{jobKey}")]
    [ProducesResponseType(typeof(ApiHttpResponse<UpdateJobSettingResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<UpdateJobSettingResultDto>>> UpdateSetting(
        [FromRoute] string jobKey,
        [FromBody] UpdateJobSettingRequest req,
        CancellationToken ct)
    {
        var result = await _mediator.Send(new UpdateJobSettingCommand(jobKey, req.Enabled), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Update job setting failed | JobKey={JobKey} | Reason={Reason} | TraceId={TraceId}",
                jobKey,
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        return Ok(new ApiHttpResponse<UpdateJobSettingResultDto>(
            Message: "Job setting updated successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }
}
