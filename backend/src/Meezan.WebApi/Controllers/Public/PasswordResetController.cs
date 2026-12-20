using MediatR;
using Meezan.Application.Features.Auth.Commands.ForgotPassword;
using Meezan.Application.Features.Auth.Commands.ResetPassword;
using Meezan.Application.Features.Auth.Commands.VerifyPasswordResetOtp;
using Meezan.Application.Features.Auth.Dtos;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.Contracts.PasswordReset;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Meezan.WebApi.Controllers.Public;

/// <summary>
/// Handles password reset OTP generation, OTP verification, and final password replacement.
/// </summary>
[ApiController]
[Route("api/auth/password")]
public class PasswordResetController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<PasswordResetController> _logger;

    public PasswordResetController(
        IMediator mediator,
        ILogger<PasswordResetController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Initiates a password reset flow by sending an OTP over the requested channel.
    /// </summary>
    /// <param name="req">User identifier (email or phone) and delivery channel.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Password reset initiation confirmation.</returns>
    /// <response code="200">Password reset OTP initiated successfully.</response>
    /// <response code="400">Invalid request or unsupported channel.</response>
    [HttpPost("forgot")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    [ProducesResponseType(typeof(ApiHttpResponse<ForgotPasswordResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<ForgotPasswordResponseDto>>> Forgot(
        [FromBody] ForgotPasswordRequest req,
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new ForgotPasswordCommand(req.Identifier, req.Channel), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Forgot password failed | Channel={Channel} | StatusCode={StatusCode} | Reason={Reason} | TraceId={TraceId}",
                req.Channel,
                result.StatusCode,
                result.ErrorMessage,
                traceId);

            return StatusCode(result.StatusCode, new ApiErrorResponse(result.ErrorMessage ?? "Password reset request failed.", traceId));
        }

        return Ok(new ApiHttpResponse<ForgotPasswordResponseDto>(
            Message: "Password reset OTP sent",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Verifies a password reset OTP code and returns a short-lived reset token.
    /// </summary>
    /// <param name="req">Identifier, channel, and OTP code payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Reset token payload for completing password reset.</returns>
    /// <response code="200">OTP verified successfully.</response>
    /// <response code="400">OTP is invalid, expired, or locked out.</response>
    [HttpPost("verify-otp")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    [ProducesResponseType(typeof(ApiHttpResponse<VerifyOtpResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<VerifyOtpResponseDto>>> VerifyOtp(
        [FromBody] VerifyOtpRequest req,
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new VerifyPasswordResetOtpCommand(req.Identifier, req.Channel, req.Code), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Verify password reset OTP failed | Channel={Channel} | StatusCode={StatusCode} | Reason={Reason} | TraceId={TraceId}",
                req.Channel,
                result.StatusCode,
                result.ErrorMessage,
                traceId);

            return StatusCode(result.StatusCode, new ApiErrorResponse(result.ErrorMessage ?? "OTP verification failed.", traceId));
        }

        return Ok(new ApiHttpResponse<VerifyOtpResponseDto>(
            Message: "OTP verified successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Resets the user's password using a verified reset token.
    /// </summary>
    /// <param name="req">Reset token and new password payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Password reset confirmation message.</returns>
    /// <response code="200">Password reset successfully.</response>
    /// <response code="400">Reset token is invalid or password violates policy.</response>
    [HttpPost("reset")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    [ProducesResponseType(typeof(ApiHttpMessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpMessageResponse>> Reset(
        [FromBody] ResetPasswordRequest req,
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new ResetPasswordCommand(req.ResetToken, req.NewPassword), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Password reset failed | StatusCode={StatusCode} | Reason={Reason} | TraceId={TraceId}",
                result.StatusCode,
                result.ErrorMessage,
                traceId);

            return StatusCode(result.StatusCode, new ApiErrorResponse(result.ErrorMessage ?? "Password reset failed.", traceId));
        }

        return Ok(new ApiHttpMessageResponse(
            Message: result.Data ?? "Password reset successfully",
            TraceId: traceId));
    }
}
