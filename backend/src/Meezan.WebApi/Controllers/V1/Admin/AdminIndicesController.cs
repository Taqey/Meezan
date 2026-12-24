using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Indices.Commands.ImportMembers;
using Meezan.Application.Features.Indices.Commands.RemoveMember;
using Meezan.Application.Features.Indices.Commands.SetMember;
using Meezan.Application.Features.Indices.Common.Dtos;
using Meezan.Application.Features.Indices.Queries.GetAdminIndices;
using Meezan.Application.Features.Indices.Queries.GetMembers;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.HostingV1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.V1.Admin;

/// <summary>Indices and their members, for the admin.</summary>
[ApiController]
[Route("api/v1/admin/indices")]
[Produces("application/json")]
[Authorize(Roles = AdminRole.Name)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status403Forbidden)]
public sealed class AdminIndicesController(IMediator mediator, ILogger<AdminIndicesController> logger) : ControllerBase
{
    private const int LargestFile = 5 * 1024 * 1024;

    /// <summary>Indices with their size and the sum of their weights.</summary>
    [HttpGet]
    [ProducesResponseType<ApiHttpResponse<IReadOnlyList<AdminIndexDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<IReadOnlyList<AdminIndexDto>>>> GetIndices(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetAdminIndicesQuery(), cancellationToken), logger);

    /// <summary>Members, heaviest first.</summary>
    [HttpGet("{code}/members")]
    [ProducesResponseType<ApiHttpResponse<PageDto<AdminIndexMemberDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<PageDto<AdminIndexMemberDto>>>> GetMembers(string code, CancellationToken cancellationToken, int page = 1, int pageSize = 50) =>
        this.Reply(await mediator.Send(new GetIndexMembersQuery(code, page, pageSize), cancellationToken), logger);

    /// <summary>Adds a stock or changes its weight.</summary>
    [HttpPut("{code}/members/{ticker}")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> SetMember(string code, string ticker, IndexWeightBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new SetIndexMemberCommand(code, ticker, body.WeightPct), cancellationToken), logger);

    /// <summary>Takes a stock out of the index.</summary>
    [HttpDelete("{code}/members/{ticker}")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> RemoveMember(string code, string ticker, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new RemoveIndexMemberCommand(code, ticker), cancellationToken), logger);

    /// <summary>Replaces the members with those of the exchange's file.</summary>
    [HttpPost("{code}/members/file")]
    [RequestSizeLimit(LargestFile)]
    [ProducesResponseType<ApiHttpResponse<IndexImportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<IndexImportDto>>> Import(string code, IFormFile file, CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();
        return this.Reply(await mediator.Send(new ImportIndexMembersCommand(code, stream, file.FileName), cancellationToken), logger);
    }
}
