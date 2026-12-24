using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Commands.AddFunds;
using Meezan.Application.Features.DataSources.Commands.DecideFoundFund;
using Meezan.Application.Features.DataSources.Commands.FillFundHistory;
using Meezan.Application.Features.DataSources.Commands.RefreshFundPrices;
using Meezan.Application.Features.DataSources.Common.Dtos;
using Meezan.Application.Features.Funds.Commands.EvictFundCache;
using Meezan.Application.Features.Funds.Commands.UpdateFund;
using Meezan.Application.Features.Funds.Commands.UpdateManager;
using Meezan.Application.Features.Funds.Common.Dtos;
using Meezan.Application.Features.Funds.Queries.GetAdminFund;
using Meezan.Application.Features.Funds.Queries.GetAdminFunds;
using Meezan.Application.Features.Funds.Queries.GetFundManagers;
using Meezan.Application.Features.Funds.Queries.GetFundSummary;
using Meezan.WebApi.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Admin;

/// <summary>Funds and the companies that run them, for the admin.</summary>
[ApiController]
[Route("api/v1/admin")]
[Produces("application/json")]
[Authorize(Roles = AdminRole.Name)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status403Forbidden)]
public sealed class AdminFundsController(IMediator mediator, ILogger<AdminFundsController> logger) : ControllerBase
{
    /// <summary>Every fund, hidden ones included.</summary>
    [HttpGet("funds")]
    [ProducesResponseType<ApiHttpResponse<PageDto<AdminFundRowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PageDto<AdminFundRowDto>>>> GetFunds([FromQuery] GetAdminFundsQuery query, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(query, cancellationToken), logger);

    /// <summary>How many funds there are, and how many need a look.</summary>
    [HttpGet("funds/summary")]
    [ProducesResponseType<ApiHttpResponse<AdminFundSummaryDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<AdminFundSummaryDto>>> GetSummary(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetFundSummaryQuery(), cancellationToken), logger);

    /// <summary>Every field of a fund.</summary>
    [HttpGet("funds/{code}")]
    [ProducesResponseType<ApiHttpResponse<AdminFundDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<AdminFundDto>>> GetFund(string code, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetAdminFundQuery(code), cancellationToken), logger);

    /// <summary>Replaces the fields the admin owns.</summary>
    [HttpPut("funds/{code}")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> UpdateFund(string code, SaveFundBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new UpdateFundCommand(code, body), cancellationToken), logger);

    /// <summary>Fetches the latest prices of up to three funds now.</summary>
    [HttpPost("funds/refresh/prices")]
    [ProducesResponseType<ApiHttpResponse<SyncResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<SyncResultDto>>> RefreshPrices(FundCodesBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new RefreshFundPricesCommand(body.Codes ?? []), cancellationToken), logger);

    /// <summary>Adds up to three funds the check for new funds reported.</summary>
    [HttpPost("funds/found/add")]
    [ProducesResponseType<ApiHttpResponse<SyncResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<SyncResultDto>>> AddFound(AddFundsBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new AddFundsCommand(body.Codes ?? [], body.EvenIfSame), cancellationToken), logger);

    /// <summary>Closes a reported fund: it is one of ours, or not wanted.</summary>
    [HttpPut("funds/found/{code}")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> DecideFound(string code, DecideFoundFundBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new DecideFoundFundCommand(code, body.SameAs), cancellationToken), logger);

    /// <summary>Adds the missing days of up to three funds now.</summary>
    [HttpPost("funds/refresh/history")]
    [ProducesResponseType<ApiHttpResponse<SyncResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<SyncResultDto>>> FillHistory(FillHistoryBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new FillFundHistoryCommand(body.Codes ?? [], body.Overwrite), cancellationToken), logger);

    /// <summary>Drops every cached answer about funds, after a change made outside this API.</summary>
    [HttpDelete("funds/cache")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpMessageResponse>> EvictCache(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new EvictFundCacheCommand(), cancellationToken), logger);

    /// <summary>The companies that run funds.</summary>
    [HttpGet("managers")]
    [ProducesResponseType<ApiHttpResponse<IReadOnlyList<AdminManagerDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<IReadOnlyList<AdminManagerDto>>>> GetManagers(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetFundManagersQuery(), cancellationToken), logger);

    /// <summary>Changes the names and logo of a company.</summary>
    [HttpPut("managers/{code}")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> UpdateManager(string code, SaveManagerBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new UpdateManagerCommand(code, body), cancellationToken), logger);
}
