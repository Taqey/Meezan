using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Commands.FillFundGaps;
using Meezan.Application.Features.DataSources.Commands.RefreshFundPrices;
using Meezan.Application.Features.DataSources.Commands.RefreshStockQuotes;
using Meezan.Application.Features.DataSources.Commands.RunJob;
using Meezan.Application.Features.DataSources.Commands.UpdateJob;
using Meezan.Application.Features.DataSources.Common.Dtos;
using Meezan.Application.Features.DataSources.Queries.GetJobs;
using Meezan.Application.Features.DataSources.Queries.GetStorageHealth;
using Meezan.Application.Features.DataSources.Queries.GetSyncRuns;
using Meezan.WebApi.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Admin;

/// <summary>Jobs, their log, and the state of the stores.</summary>
[ApiController]
[Route("api/v1/admin")]
[Produces("application/json")]
[Authorize(Roles = AdminRole.Any)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status403Forbidden)]
public sealed class AdminSyncController(IMediator mediator, ILogger<AdminSyncController> logger) : ControllerBase
{
    /// <summary>Every job, its schedule on Cairo time and its last run.</summary>
    [HttpGet("jobs")]
    [ProducesResponseType<ApiHttpResponse<IReadOnlyList<JobDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<IReadOnlyList<JobDto>>>> GetJobs(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetJobsQuery(), cancellationToken), logger);

    /// <summary>Turns a job on or off, or moves it.</summary>
    [HttpPut("jobs/{name}")]
    [Authorize(Roles = AdminRole.MarketWrite)]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> UpdateJob(string name, UpdateJobBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new UpdateJobCommand(name, body), cancellationToken), logger);

    /// <summary>Starts a job now, in the background.</summary>
    [HttpPost("jobs/{name}/run")]
    [Authorize(Roles = AdminRole.MarketWrite)]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiHttpMessageResponse>> RunJob(string name, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new RunJobCommand(name), cancellationToken), logger);

    /// <summary>What every refresh did, newest first.</summary>
    [HttpGet("sync-runs")]
    [ProducesResponseType<ApiHttpResponse<PageDto<SyncRunDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PageDto<SyncRunDto>>>> GetRuns([FromQuery] GetSyncRunsQuery query, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(query, cancellationToken), logger);

    /// <summary>Fetches the prices of up to 50 stocks now.</summary>
    [HttpPost("stocks/refresh")]
    [Authorize(Roles = AdminRole.MarketWrite)]
    [ProducesResponseType<ApiHttpResponse<SyncResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<SyncResultDto>>> RefreshStocks(RefreshStocksBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new RefreshStockQuotesCommand(body.Tickers ?? []), cancellationToken), logger);

    /// <summary>Fetches the latest price of one fund now.</summary>
    [HttpPost("funds/{code}/refresh")]
    [Authorize(Roles = AdminRole.MarketWrite)]
    [ProducesResponseType<ApiHttpResponse<SyncResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<SyncResultDto>>> RefreshFund(string code, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new RefreshFundPricesCommand([code.Trim().ToUpperInvariant()]), cancellationToken), logger);

    /// <summary>Checks funds for missing historical NAV date gaps and backfills them.</summary>
    [HttpPost("funds/gaps")]
    [Authorize(Roles = AdminRole.MarketWrite)]
    [ProducesResponseType<ApiHttpResponse<SyncResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<SyncResultDto>>> FillFundGaps(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new FillFundGapsCommand(), cancellationToken), logger);

    /// <summary>Whether SQL Server, MongoDB and Redis answer.</summary>
    [HttpGet("health")]
    [ProducesResponseType<ApiHttpResponse<StorageHealthDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<StorageHealthDto>>> GetHealth(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetStorageHealthQuery(), cancellationToken), logger);
}
