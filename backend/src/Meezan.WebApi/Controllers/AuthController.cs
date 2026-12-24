using MediatR;
using Meezan.Application.Features.Auth.Commands.ChangePassword;
using Meezan.Application.Features.Auth.Commands.DisableTwoFactor;
using Meezan.Application.Features.Auth.Commands.EnableTwoFactor;
using Meezan.Application.Features.Auth.Commands.ForgotPassword;
using Meezan.Application.Features.Auth.Commands.GoogleLogin;
using Meezan.Application.Features.Auth.Commands.Login;
using Meezan.Application.Features.Auth.Commands.Logout;
using Meezan.Application.Features.Auth.Commands.Refresh;
using Meezan.Application.Features.Auth.Commands.Register;
using Meezan.Application.Features.Auth.Commands.ResendCode;
using Meezan.Application.Features.Auth.Commands.ResetPassword;
using Meezan.Application.Features.Auth.Commands.SetupTwoFactor;
using Meezan.Application.Features.Auth.Commands.TwoFactorLogin;
using Meezan.Application.Features.Auth.Commands.VerifyEmail;
using Meezan.Application.Features.Auth.Commands.VerifyResetCode;
using Meezan.Application.Features.Auth.Common.Dtos;
using Meezan.WebApi.Filters;
using Meezan.WebApi.Requests;
using Meezan.WebApi.Responses;
using Meezan.WebApi.Startup;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Meezan.WebApi.Controllers;

/// <summary>Sign up, sign in, sessions, passwords and two-step verification.</summary>
[ApiController]
[Route("api/v1/auth")]
[Produces("application/json")]
[EnableRateLimiting(RateLimits.Auth)]
[OpenWithoutDetails]
public sealed class AuthController(IMediator mediator, ILogger<AuthController> logger) : ControllerBase
{
    /// <summary>Creates an account and emails a 6-digit code. The answer is the same for an email already in use.</summary>
    [HttpPost("register")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ApiHttpMessageResponse>> Register(RegisterBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new RegisterCommand(body), cancellationToken), logger);

    /// <summary>Confirms the email and opens the first session.</summary>
    [HttpPost("verify-email")]
    [ProducesResponseType<ApiHttpResponse<SessionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ApiHttpResponse<SessionDto>>> VerifyEmail(VerifyCodeBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new VerifyEmailCommand(body), cancellationToken), logger);

    /// <summary>Emails a new confirmation code.</summary>
    [HttpPost("resend-code")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ApiHttpMessageResponse>> ResendCode(EmailBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new ResendCodeCommand(body.Email), cancellationToken), logger);

    /// <summary>A session, a challenge for the second step, or a request to confirm the email.</summary>
    [HttpPost("login")]
    [ProducesResponseType<ApiHttpResponse<LoginResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ApiHttpResponse<LoginResultDto>>> Login(LoginBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new LoginCommand(body), cancellationToken), logger);

    /// <summary>Signs in or signs up with a Google id token. A new account answers with needsDetails.</summary>
    [HttpPost("google")]
    [ProducesResponseType<ApiHttpResponse<LoginResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ApiHttpResponse<LoginResultDto>>> Google(GoogleLoginBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GoogleLoginCommand(body), cancellationToken), logger);

    /// <summary>The second step, with an authenticator or a recovery code.</summary>
    [HttpPost("2fa/login")]
    [ProducesResponseType<ApiHttpResponse<SessionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ApiHttpResponse<SessionDto>>> TwoFactorLogin(TwoFactorLoginBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new TwoFactorLoginCommand(body), cancellationToken), logger);

    /// <summary>Swaps a refresh token for a new session. Each one works once.</summary>
    [HttpPost("refresh")]
    [ProducesResponseType<ApiHttpResponse<SessionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ApiHttpResponse<SessionDto>>> Refresh(RefreshTokenBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new RefreshCommand(body.RefreshToken), cancellationToken), logger);

    /// <summary>Ends the session.</summary>
    [HttpPost("logout")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ApiHttpMessageResponse>> Logout(RefreshTokenBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new LogoutCommand(body.RefreshToken), cancellationToken), logger);

    /// <summary>Emails a reset code. The answer is the same for unknown emails.</summary>
    [HttpPost("forgot")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ApiHttpMessageResponse>> Forgot(EmailBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new ForgotPasswordCommand(body.Email), cancellationToken), logger);

    /// <summary>Swaps the reset code for a token that allows one new password.</summary>
    [HttpPost("reset/verify")]
    [ProducesResponseType<ApiHttpResponse<ResetTokenDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ApiHttpResponse<ResetTokenDto>>> VerifyResetCode(VerifyCodeBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new VerifyResetCodeCommand(body), cancellationToken), logger);

    /// <summary>Sets the new password and ends every other session. No session comes back when two-step verification is on.</summary>
    [HttpPost("reset")]
    [ProducesResponseType<ApiHttpResponse<SessionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ApiHttpResponse<SessionDto>>> Reset(ResetPasswordBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new ResetPasswordCommand(body.Email, body.ResetToken, body.Password), cancellationToken), logger);

    /// <summary>Changes the password and ends the other sessions.</summary>
    [Authorize]
    [HttpPost("password")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ApiHttpMessageResponse>> ChangePassword(ChangePasswordBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new ChangePasswordCommand(body.Current, body.Next), cancellationToken), logger);

    /// <summary>A new key for the authenticator app.</summary>
    [Authorize]
    [HttpPost("2fa/setup")]
    [ProducesResponseType<ApiHttpResponse<TwoFactorSetupDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ApiHttpResponse<TwoFactorSetupDto>>> SetupTwoFactor(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new SetupTwoFactorCommand(), cancellationToken), logger);

    /// <summary>Turns two-step verification on and shows the recovery codes once.</summary>
    [Authorize]
    [HttpPost("2fa/enable")]
    [ProducesResponseType<ApiHttpResponse<RecoveryCodesDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ApiHttpResponse<RecoveryCodesDto>>> EnableTwoFactor(CodeBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new EnableTwoFactorCommand(body.Code), cancellationToken), logger);

    /// <summary>Turns two-step verification off.</summary>
    [Authorize]
    [HttpPost("2fa/disable")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ApiHttpMessageResponse>> DisableTwoFactor(PasswordAndCodeBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new DisableTwoFactorCommand(body.Password, body.Code), cancellationToken), logger);
}
