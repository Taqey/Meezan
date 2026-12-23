using MediatR;
using Meezan.Application.V1.Contracts.Market;
using Meezan.Application.V1.Portfolio.Commands.UpdatePicks;
using Meezan.Application.V1.Portfolio.Queries.GetPicks;
using Meezan.Application.V1.Portfolio.Queries.OptimizePortfolio;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.HostingV1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Meezan.WebApi.Controllers.V1;

/// <summary>The portfolio simplifier: the user picks, the app splits the amount.</summary>
[ApiController]
[Route("api/v1/portfolio")]
[Produces("application/json")]
[Authorize]
public sealed class PortfolioController(IMediator mediator, ILogger<PortfolioController> logger) : ControllerBase
{
    /// <summary>The stocks the user picked.</summary>
    [HttpGet("picks")]
    [ProducesResponseType<ApiHttpResponse<PicksDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<PicksDto>>> GetPicks(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetPicksQuery(), cancellationToken), logger);

    /// <summary>Replaces the picks.</summary>
    [HttpPut("picks")]
    [ProducesResponseType<ApiHttpResponse<PicksDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<PicksDto>>> UpdatePicks(PicksDto body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new UpdatePicksCommand(body.Tickers), cancellationToken), logger);

    /// <summary>Whole shares of each pick, and the cash left.</summary>
    [HttpPost("optimize")]
    [ProducesResponseType<ApiHttpResponse<OptimizeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ApiHttpResponse<OptimizeDto>>> Optimize(OptimizeBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new OptimizePortfolioQuery(body), cancellationToken), logger);
}
