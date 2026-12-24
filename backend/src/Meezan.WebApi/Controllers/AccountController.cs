using MediatR;
using Meezan.Application.Features.Users.Commands.DeleteAccount;
using Meezan.Application.Features.Users.Commands.UpdateAccount;
using Meezan.Application.Features.Users.Commands.UpdateSettings;
using Meezan.Application.Features.Users.Common.Dtos;
using Meezan.Application.Features.Users.Queries.GetAccount;
using Meezan.Application.Features.Users.Queries.GetSettings;
using Meezan.WebApi.Filters;
using Meezan.WebApi.Requests;
using Meezan.WebApi.Responses;
using Meezan.WebApi.Startup;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Meezan.WebApi.Controllers;

/// <summary>The user's own details and settings.</summary>
[ApiController]
[Route("api/v1")]
[Produces("application/json")]
[Authorize]
public sealed class AccountController(IMediator mediator, ILogger<AccountController> logger) : ControllerBase
{
    /// <summary>The account and personal details.</summary>
    [OpenWithoutDetails]
    [HttpGet("me")]
    [ProducesResponseType<ApiHttpResponse<AccountDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<AccountDto>>> GetAccount(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetAccountQuery(), cancellationToken), logger);

    /// <summary>Changes the personal details, or completes them for an account moved from the old site.</summary>
    [OpenWithoutDetails]
    [HttpPut("me")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpMessageResponse>> UpdateAccount(UpdateAccountBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new UpdateAccountCommand(body), cancellationToken), logger);

    /// <summary>Deletes the account and everything in it, for good.</summary>
    [EnableRateLimiting(RateLimits.Auth)]
    [OpenWithoutDetails]
    [HttpDelete("me")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ApiHttpMessageResponse>> DeleteAccount([FromBody] PasswordBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new DeleteAccountCommand(body.Password), cancellationToken), logger);

    /// <summary>Language, appearance and notification choices.</summary>
    [HttpGet("settings")]
    [ProducesResponseType<ApiHttpResponse<UserSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<UserSettingsDto>>> GetSettings(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetSettingsQuery(), cancellationToken), logger);

    /// <summary>Replaces the settings.</summary>
    [HttpPut("settings")]
    [ProducesResponseType<ApiHttpResponse<UserSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<UserSettingsDto>>> UpdateSettings(UserSettingsDto body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new UpdateSettingsCommand(body), cancellationToken), logger);
}
