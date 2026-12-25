using MediatR;
using Meezan.Application.Features.Portfolio.Commands.UpdatePicks;
using Meezan.Application.Features.Portfolio.Common.Dtos;
using Meezan.Application.Features.Portfolio.Queries.GetPicks;
using Meezan.Application.Features.Portfolio.Queries.OptimizePortfolio;
using Meezan.Application.Features.Portfolio.Queries.RankStocks;
using Meezan.WebApi.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers;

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

    /// <summary>The user's own picks in the order of the calculation, with the figures behind it.</summary>
    [HttpPost("rank")]
    [ProducesResponseType<ApiHttpResponse<RankDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ApiHttpResponse<RankDto>>> Rank(RankBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new RankStocksQuery(body), cancellationToken), logger);

    /// <summary>Whole shares of each pick, and the cash left.</summary>
    [HttpPost("optimize")]
    [ProducesResponseType<ApiHttpResponse<OptimizeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ApiHttpResponse<OptimizeDto>>> Optimize(OptimizeBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new OptimizePortfolioQuery(body), cancellationToken), logger);
}
