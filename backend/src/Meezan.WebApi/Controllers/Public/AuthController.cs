using MediatR;
using Meezan.Application.Features.Auth.Commands.ChangePassword;
using Meezan.Application.Features.Auth.Commands.Login;
using Meezan.Application.Features.Auth.Commands.Logout;
using Meezan.Application.Features.Auth.Commands.RefreshToken;
using Meezan.Application.Features.Auth.Commands.Register;
using Meezan.Application.Features.Auth.Commands.SendEmailVerification;
using Meezan.Application.Features.Auth.Commands.UpdateProfile;
using Meezan.Application.Features.Auth.Commands.VerifyEmail;
using Meezan.Application.Features.Auth.Dtos;
using Meezan.Application.Features.Auth.Queries.GetCurrentUser;
using Meezan.WebApi.Common;
using Meezan.WebApi.Contracts.Auth;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Meezan.WebApi.Controllers.Public;

/// <summary>
/// Handles user registration, login, token refresh rotation, logout, and current user profile retrieval.
/// </summary>
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IMediator mediator,
        ILogger<AuthController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Registers a new user account and issues an initial authentication session.
    /// </summary>
    /// <param name="req">Registration details payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The created authentication session and user profile.</returns>
    /// <response code="200">User registered successfully.</response>
    /// <response code="400">Invalid registration payload.</response>
    /// <response code="409">Email or phone number is already registered.</response>
    [HttpPost("register")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    [ProducesResponseType(typeof(ApiHttpResponse<AuthSessionResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiHttpResponse<AuthSessionResultDto>>> Register(
        [FromBody] RegisterRequest req,
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new RegisterCommand(req.Email, req.Password, req.FullName, req.PhoneNumber), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Register failed | StatusCode={StatusCode} | Reason={Reason} | TraceId={TraceId}",
                result.StatusCode,
                result.ErrorMessage,
                traceId);

            return StatusCode(result.StatusCode, new ApiErrorResponse(result.ErrorMessage ?? "Registration failed.", traceId));
        }

        return Ok(new ApiHttpResponse<AuthSessionResultDto>(
            Message: "User registered successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Authenticates a user and returns either an authentication session or a two-factor challenge.
    /// </summary>
    /// <param name="req">Login credentials payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Login outcome containing either the session or a 2FA challenge.</returns>
    /// <response code="200">Login succeeded or requires two-factor verification.</response>
    /// <response code="400">Invalid login payload.</response>
    /// <response code="401">Invalid credentials.</response>
    [HttpPost("login")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    [ProducesResponseType(typeof(ApiHttpResponse<LoginOutcomeDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<LoginOutcomeDto>>> Login(
        [FromBody] LoginRequest req,
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new LoginCommand(req.Email, req.Password), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Login failed | StatusCode={StatusCode} | Reason={Reason} | TraceId={TraceId}",
                result.StatusCode,
                result.ErrorMessage,
                traceId);

            return StatusCode(result.StatusCode, new ApiErrorResponse(result.ErrorMessage ?? "Login failed.", traceId));
        }

        var message = result.Data!.Challenge is not null
            ? "Two-factor authentication required"
            : "Login successful";

        return Ok(new ApiHttpResponse<LoginOutcomeDto>(
            Message: message,
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Rotates a valid refresh token and issues a new authentication session.
    /// </summary>
    /// <param name="req">Refresh token payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Refreshed authentication session.</returns>
    /// <response code="200">Token refreshed successfully.</response>
    /// <response code="401">Refresh token is invalid, expired, or reused.</response>
    [HttpPost("refresh")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    [ProducesResponseType(typeof(ApiHttpResponse<AuthSessionResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<AuthSessionResultDto>>> Refresh(
        [FromBody] RefreshRequest req,
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new RefreshTokenCommand(req.RefreshToken), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Token refresh failed | StatusCode={StatusCode} | Reason={Reason} | TraceId={TraceId}",
                result.StatusCode,
                result.ErrorMessage,
                traceId);

            return StatusCode(result.StatusCode, new ApiErrorResponse(result.ErrorMessage ?? "Token refresh failed.", traceId));
        }

        return Ok(new ApiHttpResponse<AuthSessionResultDto>(
            Message: "Token refreshed successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Revokes the provided refresh token and ends the user session.
    /// </summary>
    /// <param name="req">Logout request containing the refresh token to revoke.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Logout confirmation message.</returns>
    /// <response code="200">Logged out successfully.</response>
    [HttpPost("logout")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    [ProducesResponseType(typeof(ApiHttpMessageResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpMessageResponse>> Logout(
        [FromBody] LogoutRequest req,
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        await _mediator.Send(new LogoutCommand(req.RefreshToken), ct);

        return Ok(new ApiHttpMessageResponse(
            Message: "Logged out successfully",
            TraceId: traceId));
    }

    /// <summary>
    /// Returns the authenticated user's profile summary.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Current authenticated user profile.</returns>
    /// <response code="200">User profile retrieved successfully.</response>
    /// <response code="401">User is not authenticated.</response>
    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(typeof(ApiHttpResponse<AuthUserProfileDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<AuthUserProfileDto>>> Me(CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetCurrentUserQuery(), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get current user failed | Reason={Reason} | TraceId={TraceId}",
                result.ErrorMessage,
                traceId);

            return Unauthorized(new ApiErrorResponse(result.ErrorMessage ?? "Unauthorized.", traceId));
        }

        return Ok(new ApiHttpResponse<AuthUserProfileDto>(
            Message: "User profile retrieved successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Updates the authenticated user's profile information (full name, email, and phone number).
    /// </summary>
    /// <param name="req">Updated profile payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The updated user profile.</returns>
    /// <response code="200">Profile updated successfully.</response>
    /// <response code="400">Invalid profile details.</response>
    /// <response code="401">User is not authenticated.</response>
    /// <response code="409">Email address is already in use by another account.</response>
    [Authorize]
    [HttpPut("me")]
    [ProducesResponseType(typeof(ApiHttpResponse<AuthUserProfileDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiHttpResponse<AuthUserProfileDto>>> UpdateProfile(
        [FromBody] UpdateProfileRequest req,
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(
            new UpdateProfileCommand(req.FullName, req.Email, req.PhoneNumber),
            ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Update profile failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                traceId);

            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<AuthUserProfileDto>(
            Message: "Profile updated successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Changes the authenticated user's password (or sets an initial password for OAuth-only accounts).
    /// </summary>
    /// <param name="req">Current and new password payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Password change confirmation message.</returns>
    /// <response code="200">Password updated successfully.</response>
    /// <response code="400">Current password is incorrect or new password does not meet requirements.</response>
    /// <response code="401">User is not authenticated.</response>
    [Authorize]
    [HttpPost("change-password")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    [ProducesResponseType(typeof(ApiHttpMessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpMessageResponse>> ChangePassword(
        [FromBody] ChangePasswordRequest req,
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(
            new ChangePasswordCommand(req.CurrentPassword, req.NewPassword),
            ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Change password failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                traceId);

            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpMessageResponse(
            Message: result.Message,
            TraceId: traceId));
    }

    /// <summary>
    /// Sends a 6-digit verification OTP code to the authenticated user's email address.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Verification email delivery status.</returns>
    /// <response code="200">Verification code sent or email already confirmed.</response>
    /// <response code="401">User is not authenticated.</response>
    [Authorize]
    [HttpPost("email/send-verification")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    [ProducesResponseType(typeof(ApiHttpResponse<SendEmailVerificationResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<SendEmailVerificationResponseDto>>> SendEmailVerification(
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new SendEmailVerificationCommand(), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Send email verification failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                traceId);

            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<SendEmailVerificationResponseDto>(
            Message: result.Message,
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Verifies the authenticated user's email address using a 6-digit OTP code.
    /// </summary>
    /// <param name="req">Verification code payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Updated authenticated user profile with confirmed email flag.</returns>
    /// <response code="200">Email verified successfully.</response>
    /// <response code="400">Verification code is missing, invalid, or expired.</response>
    /// <response code="401">User is not authenticated.</response>
    [Authorize]
    [HttpPost("email/verify")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    [ProducesResponseType(typeof(ApiHttpResponse<AuthUserProfileDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<AuthUserProfileDto>>> VerifyEmail(
        [FromBody] VerifyEmailRequest req,
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new VerifyEmailCommand(req.Code), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Verify email failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                traceId);

            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<AuthUserProfileDto>(
            Message: result.Message,
            TraceId: traceId,
            Data: result.Data));
    }
}
