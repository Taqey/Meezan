using MediatR;
using Meezan.Application.V1.Contracts.Money;
using Meezan.Application.V1.Money.Queries.GetBreakdown;
using Meezan.Application.V1.Money.Queries.GetStats;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.HostingV1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Meezan.WebApi.Controllers.V1;

/// <summary>Where the money went.</summary>
[ApiController]
[Route("api/v1/money/stats")]
[Produces("application/json")]
[Authorize]
public sealed class StatsController(IMediator mediator, ILogger<StatsController> logger) : ControllerBase
{
    /// <summary>Totals by week, month or year, with the average.</summary>
    [HttpGet]
    [ProducesResponseType<ApiHttpResponse<StatsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<StatsDto>>> Get(StatsUnit unit = StatsUnit.Month, CancellationToken cancellationToken = default) =>
        this.Reply(await mediator.Send(new GetStatsQuery(unit), cancellationToken), logger);

    /// <summary>One period split by group, or by the items of a group.</summary>
    [HttpGet("breakdown")]
    [ProducesResponseType<ApiHttpResponse<IReadOnlyList<BreakdownSliceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<IReadOnlyList<BreakdownSliceDto>>>> GetBreakdown(StatsUnit unit, string key, int? parentId, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetBreakdownQuery(unit, key, parentId), cancellationToken), logger);
}
