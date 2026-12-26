using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Support.Commands.UpdateSupportMessageStatus;
using Meezan.Application.Features.Support.Queries.GetAdminSupportMessages;
using Meezan.WebApi.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Admin;

/// <summary>Support inbox for reviewing and resolving user messages.</summary>
[ApiController]
[Route("api/v1/admin/support")]
[Produces("application/json")]
[Authorize(Roles = AdminRole.SupportRead)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status403Forbidden)]
public sealed class AdminSupportController(IMediator mediator, ILogger<AdminSupportController> logger) : ControllerBase
{
    /// <summary>Lists support messages filtered by status, topic, or search term.</summary>
    [HttpGet]
    [ProducesResponseType<ApiHttpResponse<PageDto<AdminSupportMessageDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PageDto<AdminSupportMessageDto>>>> GetMessages([FromQuery] GetAdminSupportMessagesQuery query, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(query, cancellationToken), logger);

    /// <summary>Marks a support message as open, resolved, or closed.</summary>
    [HttpPut("{id:long}")]
    [Authorize(Roles = AdminRole.SupportManage)]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> UpdateStatus(long id, UpdateSupportMessageStatusBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new UpdateSupportMessageStatusCommand(id, body.Status), cancellationToken), logger);
}
