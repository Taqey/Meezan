using MediatR;
using Meezan.Application.V1.Admin.Audit.Queries.GetAudit;
using Meezan.Application.V1.Contracts.Admin;
using Meezan.Application.V1.Contracts.Common;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.HostingV1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.V1.Admin;

/// <summary>Who changed what.</summary>
[ApiController]
[Route("api/v1/admin/audit")]
[Produces("application/json")]
[Authorize(Roles = AdminRole.Name)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status403Forbidden)]
public sealed class AdminAuditController(IMediator mediator, ILogger<AdminAuditController> logger) : ControllerBase
{
    /// <summary>Changes of one kind of row, newest first.</summary>
    [HttpGet]
    [ProducesResponseType<ApiHttpResponse<PageDto<AdminAuditDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PageDto<AdminAuditDto>>>> GetAudit([FromQuery] GetAuditQuery query, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(query, cancellationToken), logger);
}
