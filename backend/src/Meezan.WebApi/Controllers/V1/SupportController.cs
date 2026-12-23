using MediatR;
using Meezan.Application.V1.Contracts.Account;
using Meezan.Application.V1.Support.Commands.RegisterDevice;
using Meezan.Application.V1.Support.Commands.SendSupportMessage;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.HostingV1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Meezan.WebApi.Controllers.V1;

/// <summary>Messages to us, and phones to notify.</summary>
[ApiController]
[Route("api/v1")]
[Produces("application/json")]
[Authorize]
public sealed class SupportController(IMediator mediator, ILogger<SupportController> logger) : ControllerBase
{
    /// <summary>Sends a message.</summary>
    [HttpPost("support")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpMessageResponse>> Send(SupportMessageBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new SendSupportMessageCommand(body), cancellationToken), logger);

    /// <summary>Registers a phone for notifications.</summary>
    [HttpPost("devices")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpMessageResponse>> RegisterDevice(DeviceBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new RegisterDeviceCommand(body), cancellationToken), logger);
}
