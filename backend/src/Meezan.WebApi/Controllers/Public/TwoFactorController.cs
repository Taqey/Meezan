using MediatR;
using Meezan.Application.Features.Auth.Commands.DisableTwoFactor;
using Meezan.Application.Features.Auth.Commands.EnableTwoFactor;
using Meezan.Application.Features.Auth.Commands.SendTwoFactorLoginOtp;
using Meezan.Application.Features.Auth.Commands.SetupTwoFactor;
using Meezan.Application.Features.Auth.Commands.VerifyTwoFactorLogin;
using Meezan.Application.Features.Auth.Dtos;
using Meezan.Application.Features.Auth.Queries.GetTwoFactorStatus;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.Contracts.TwoFactor;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Meezan.WebApi.Controllers.Public;

/// <summary>
/// Manages two-factor authentication setup, activation, deactivation, and login challenge verification.
/// </summary>
[ApiController]
[Route("api/auth/2fa")]
public class TwoFactorController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<TwoFactorController> _logger;

    public TwoFactorController(
        IMediator mediator,
        ILogger<TwoFactorController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Returns the authenticated user's current two-factor authentication status.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Two-factor status metadata.</returns>
    /// <response code="200">Two-factor status retrieved successfully.</response>
    /// <response code="401">User is not authenticated.</response>
    [Authorize]
    [HttpGet("status")]
    [ProducesResponseType(typeof(ApiHttpResponse<TwoFactorStatusDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<TwoFactorStatusDto>>> Status(CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetTwoFactorStatusQuery(), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Get 2FA status failed | Reason={Reason} | TraceId={TraceId}", result.ErrorMessage, traceId);
            return Unauthorized(new ApiErrorResponse(result.ErrorMessage ?? "Unauthorized.", traceId));
        }

        return Ok(new ApiHttpResponse<TwoFactorStatusDto>(
            Message: "Two-factor status retrieved successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Generates authenticator setup details for enabling two-factor authentication.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Shared key and authenticator URI for TOTP setup.</returns>
    /// <response code="200">Two-factor setup details generated successfully.</response>
    /// <response code="401">User is not authenticated.</response>
    [Authorize]
    [HttpPost("setup")]
    [ProducesResponseType(typeof(ApiHttpResponse<TwoFactorSetupResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<TwoFactorSetupResultDto>>> Setup(CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new SetupTwoFactorCommand(), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Setup 2FA failed | Reason={Reason} | TraceId={TraceId}", result.ErrorMessage, traceId);
            return Unauthorized(new ApiErrorResponse(result.ErrorMessage ?? "Unauthorized.", traceId));
        }

        return Ok(new ApiHttpResponse<TwoFactorSetupResultDto>(
            Message: "Two-factor setup generated successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Enables two-factor authentication after verifying a valid TOTP code.
    /// </summary>
    /// <param name="req">Authenticator verification code payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Updated two-factor enabled state.</returns>
    /// <response code="200">Two-factor authentication enabled successfully.</response>
    /// <response code="400">Verification code is invalid.</response>
    /// <response code="401">User is not authenticated.</response>
    [Authorize]
    [HttpPost("enable")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    [ProducesResponseType(typeof(ApiHttpResponse<TwoFactorToggleResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<TwoFactorToggleResponseDto>>> Enable(
        [FromBody] EnableTwoFactorRequest req,
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new EnableTwoFactorCommand(req.Code), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Enable 2FA failed | StatusCode={StatusCode} | Reason={Reason} | TraceId={TraceId}",
                result.StatusCode,
                result.ErrorMessage,
                traceId);

            return result.StatusCode == 401
                ? Unauthorized(new ApiErrorResponse(result.ErrorMessage ?? "Unauthorized.", traceId))
                : StatusCode(result.StatusCode, new ApiErrorResponse(result.ErrorMessage ?? "Failed to enable 2FA.", traceId));
        }

        return Ok(new ApiHttpResponse<TwoFactorToggleResponseDto>(
            Message: "Two-factor authentication enabled successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Disables two-factor authentication after verifying the user's password or TOTP code.
    /// </summary>
    /// <param name="req">Password and/or TOTP verification code payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Updated two-factor disabled state.</returns>
    /// <response code="200">Two-factor authentication disabled successfully.</response>
    /// <response code="400">Verification failed or missing credentials.</response>
    /// <response code="401">User is not authenticated.</response>
    [Authorize]
    [HttpPost("disable")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    [ProducesResponseType(typeof(ApiHttpResponse<TwoFactorToggleResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<TwoFactorToggleResponseDto>>> Disable(
        [FromBody] DisableTwoFactorRequest req,
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new DisableTwoFactorCommand(req.Password, req.Code), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Disable 2FA failed | StatusCode={StatusCode} | Reason={Reason} | TraceId={TraceId}",
                result.StatusCode,
                result.ErrorMessage,
                traceId);

            return result.StatusCode == 401
                ? Unauthorized(new ApiErrorResponse(result.ErrorMessage ?? "Unauthorized.", traceId))
                : StatusCode(result.StatusCode, new ApiErrorResponse(result.ErrorMessage ?? "Failed to disable 2FA.", traceId));
        }

        return Ok(new ApiHttpResponse<TwoFactorToggleResponseDto>(
            Message: "Two-factor authentication disabled successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Verifies a two-factor login challenge using an authenticator or OTP code and issues a session.
    /// </summary>
    /// <param name="req">Challenge token, verification code, and method payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Issued authentication session upon successful verification.</returns>
    /// <response code="200">Two-factor login verified successfully.</response>
    /// <response code="400">Verification code or method is invalid.</response>
    /// <response code="401">Challenge token is invalid or expired.</response>
    [HttpPost("verify-login")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    [ProducesResponseType(typeof(ApiHttpResponse<AuthSessionResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<AuthSessionResultDto>>> VerifyLogin(
        [FromBody] VerifyLoginTwoFactorRequest req,
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new VerifyTwoFactorLoginCommand(req.ChallengeToken, req.Code, req.Method), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Verify 2FA login failed | Method={Method} | StatusCode={StatusCode} | Reason={Reason} | TraceId={TraceId}",
                req.Method,
                result.StatusCode,
                result.ErrorMessage,
                traceId);

            return StatusCode(result.StatusCode, new ApiErrorResponse(result.ErrorMessage ?? "Two-factor verification failed.", traceId));
        }

        return Ok(new ApiHttpResponse<AuthSessionResultDto>(
            Message: "Two-factor verification succeeded",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Sends a one-time login OTP code for an active two-factor challenge.
    /// </summary>
    /// <param name="req">Challenge token and delivery channel payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>OTP delivery confirmation payload.</returns>
    /// <response code="200">Login OTP sent successfully.</response>
    /// <response code="400">Unsupported channel or delivery failure.</response>
    /// <response code="401">Challenge token is invalid or expired.</response>
    [HttpPost("send-login-otp")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    [ProducesResponseType(typeof(ApiHttpResponse<SendLoginOtpResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<SendLoginOtpResponseDto>>> SendLoginOtp(
        [FromBody] SendLoginOtpRequest req,
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new SendTwoFactorLoginOtpCommand(req.ChallengeToken, req.Channel), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Send 2FA login OTP failed | Channel={Channel} | StatusCode={StatusCode} | Reason={Reason} | TraceId={TraceId}",
                req.Channel,
                result.StatusCode,
                result.ErrorMessage,
                traceId);

            return StatusCode(result.StatusCode, new ApiErrorResponse(result.ErrorMessage ?? "Failed to send login OTP.", traceId));
        }

        return Ok(new ApiHttpResponse<SendLoginOtpResponseDto>(
            Message: "Login OTP sent successfully",
            TraceId: traceId,
            Data: result.Data));
    }
}
