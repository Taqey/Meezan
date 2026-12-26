using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Users.Commands.UpdateAdminUserRole;
using Meezan.Application.Features.Users.Commands.UpdateAdminUserStatus;
using Meezan.Application.Features.Users.Queries.GetAdminPermissions;
using Meezan.Application.Features.Users.Queries.GetAdminUser;
using Meezan.Application.Features.Users.Queries.GetAdminUsers;
using Meezan.WebApi.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Admin;

/// <summary>Admin CRM for user accounts, roles, suspension, and active admin permissions.</summary>
[ApiController]
[Route("api/v1/admin")]
[Produces("application/json")]
[Authorize(Roles = AdminRole.Any)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status403Forbidden)]
public sealed class AdminUsersController(IMediator mediator, ILogger<AdminUsersController> logger) : ControllerBase
{
    /// <summary>Returns the current admin's role and explicit permissions.</summary>
    [HttpGet("me/permissions")]
    [ProducesResponseType<ApiHttpResponse<AdminPermissionsDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<AdminPermissionsDto>>> GetMyPermissions(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetAdminPermissionsQuery(), cancellationToken), logger);

    /// <summary>Lists users with search, role, and status filters.</summary>
    [HttpGet("users")]
    [Authorize(Roles = AdminRole.UsersRead)]
    [ProducesResponseType<ApiHttpResponse<PageDto<AdminUserRowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PageDto<AdminUserRowDto>>>> GetUsers([FromQuery] GetAdminUsersQuery query, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(query, cancellationToken), logger);

    /// <summary>Returns details for a single user account.</summary>
    [HttpGet("users/{id}")]
    [Authorize(Roles = AdminRole.UsersRead)]
    [ProducesResponseType<ApiHttpResponse<AdminUserDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<AdminUserDetailDto>>> GetUser(string id, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetAdminUserQuery(id), cancellationToken), logger);

    /// <summary>Suspends or unsuspends a user account.</summary>
    [HttpPut("users/{id}/status")]
    [Authorize(Roles = AdminRole.UsersManage)]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> UpdateStatus(string id, UpdateAdminUserStatusBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new UpdateAdminUserStatusCommand(id, body.Suspended), cancellationToken), logger);

    /// <summary>Assigns an admin or standard role to a user account.</summary>
    [HttpPut("users/{id}/role")]
    [Authorize(Roles = AdminRole.SuperAdminOnly)]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> UpdateRole(string id, UpdateAdminUserRoleBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new UpdateAdminUserRoleCommand(id, body.Role), cancellationToken), logger);
}
