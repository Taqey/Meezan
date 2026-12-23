using MediatR;
using Meezan.Application.V1.Contracts.Account;
using Meezan.Application.V1.Contracts.Common;
using Meezan.Application.V1.Contracts.Market;
using Meezan.Application.V1.Market.Queries.GetChart;
using Meezan.Application.V1.Market.Queries.GetFund;
using Meezan.Application.V1.Market.Queries.GetFundAbout;
using Meezan.Application.V1.Market.Queries.GetFundCategories;
using Meezan.Application.V1.Market.Queries.GetFunds;
using Meezan.Infrastructure.CachingV1.OutputCaching;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.HostingV1;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Logging;

namespace Meezan.WebApi.Controllers.V1;

/// <summary>Mutual funds.</summary>
[ApiController]
[Route("api/v1/market/funds")]
[Produces("application/json")]
public sealed class FundsController(IMediator mediator, ILogger<FundsController> logger) : ControllerBase
{
    /// <summary>The tree of fund kinds with counts.</summary>
    [OutputCache(PolicyName = OutputCachePolicies.Funds)]
    [HttpGet("categories")]
    [ProducesResponseType<ApiHttpResponse<IReadOnlyList<FundCategoryDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<IReadOnlyList<FundCategoryDto>>>> GetCategories(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetFundCategoriesQuery(), cancellationToken), logger);

    /// <summary>Funds, filtered and sorted.</summary>
    [OutputCache(PolicyName = OutputCachePolicies.Funds)]
    [HttpGet]
    [ProducesResponseType<ApiHttpResponse<PageDto<FundRowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PageDto<FundRowDto>>>> GetList([FromQuery] FundQuery query, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetFundsQuery(query), cancellationToken), logger);

    /// <summary>One fund.</summary>
    [OutputCache(PolicyName = OutputCachePolicies.Fund)]
    [HttpGet("{code}")]
    [ProducesResponseType<ApiHttpResponse<FundDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<FundDetailDto>>> Get(string code, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetFundQuery(code), cancellationToken), logger);

    /// <summary>At most 250 prices.</summary>
    [OutputCache(PolicyName = OutputCachePolicies.FundHistory)]
    [HttpGet("{code}/chart")]
    [ProducesResponseType<ApiHttpResponse<ChartDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<ChartDto>>> GetChart(string code, ChartRange range = ChartRange.Year, CancellationToken cancellationToken = default) =>
        this.Reply(await mediator.Send(new GetChartQuery(FavouriteKind.Fund, code, range), cancellationToken), logger);

    /// <summary>The description and similar funds.</summary>
    [OutputCache(PolicyName = OutputCachePolicies.FundHistory)]
    [HttpGet("{code}/about")]
    [ProducesResponseType<ApiHttpResponse<FundAboutDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<FundAboutDto>>> GetAbout(string code, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetFundAboutQuery(code), cancellationToken), logger);
}
