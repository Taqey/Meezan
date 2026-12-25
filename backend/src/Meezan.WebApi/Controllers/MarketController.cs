using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Indices.Common.Dtos;
using Meezan.Application.Features.Indices.Queries.GetIndices;
using Meezan.Application.Features.Market.Common.Dtos;
using Meezan.Application.Features.Market.Queries.GetChart;
using Meezan.Application.Features.Market.Queries.GetGold;
using Meezan.Application.Features.Market.Queries.GetGoldChart;
using Meezan.Application.Features.Market.Queries.GetMap;
using Meezan.Application.Features.Market.Queries.Search;
using Meezan.Application.Features.Shariah.Queries.CalculatePurification;
using Meezan.Application.Features.Stocks.Common.Dtos;
using Meezan.Application.Features.Stocks.Queries.GetSectors;
using Meezan.Infrastructure.Caching.OutputCaching;
using Meezan.WebApi.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Meezan.WebApi.Controllers;

/// <summary>Indices, sectors, gold, maps, search and purification.</summary>
[ApiController]
[Route("api/v1/market")]
[Produces("application/json")]
public sealed class MarketController(IMediator mediator, ILogger<MarketController> logger) : ControllerBase
{
    /// <summary>Indices with today's change.</summary>
    [OutputCache(PolicyName = OutputCachePolicies.Overview)]
    [HttpGet("indices")]
    [ProducesResponseType<ApiHttpResponse<IReadOnlyList<IndexRowDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<IReadOnlyList<IndexRowDto>>>> GetIndices(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetIndicesQuery(), cancellationToken), logger);

    /// <summary>At most 250 closes of an index.</summary>
    [OutputCache(PolicyName = OutputCachePolicies.Overview)]
    [HttpGet("indices/{code}/chart")]
    [ProducesResponseType<ApiHttpResponse<ChartDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<ChartDto>>> GetIndexChart(string code, ChartRange range = ChartRange.Year, CancellationToken cancellationToken = default) =>
        this.Reply(await mediator.Send(new GetChartQuery(PriceSeriesKind.Index, code, range), cancellationToken), logger);

    /// <summary>Sectors with today's change.</summary>
    [OutputCache(PolicyName = OutputCachePolicies.Overview)]
    [HttpGet("sectors")]
    [ProducesResponseType<ApiHttpResponse<IReadOnlyList<SectorRowDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<IReadOnlyList<SectorRowDto>>>> GetSectors(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetSectorsQuery(), cancellationToken), logger);

    /// <summary>Gold in Egypt for every karat, without workmanship.</summary>
    [OutputCache(PolicyName = OutputCachePolicies.Assumptions)]
    [HttpGet("gold")]
    [ProducesResponseType<ApiHttpResponse<GoldDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<GoldDto>>> GetGold(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetGoldQuery(), cancellationToken), logger);

    /// <summary>The sell price of 21 karat, one close a day.</summary>
    [OutputCache(PolicyName = OutputCachePolicies.Assumptions)]
    [HttpGet("gold/chart")]
    [ProducesResponseType<ApiHttpResponse<ChartDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<ChartDto>>> GetGoldChart(ChartRange range = ChartRange.Month, CancellationToken cancellationToken = default) =>
        this.Reply(await mediator.Send(new GetGoldChartQuery(range), cancellationToken), logger);

    /// <summary>Tiles sized by market value: indices, sectors, index:{code} or sector:{id}.</summary>
    [OutputCache(PolicyName = OutputCachePolicies.Overview)]
    [HttpGet("map")]
    [ProducesResponseType<ApiHttpResponse<IReadOnlyList<MapTileDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<IReadOnlyList<MapTileDto>>>> GetMap(string of, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetMapQuery(of), cancellationToken), logger);

    /// <summary>Five stocks and five funds.</summary>
    [OutputCache(PolicyName = OutputCachePolicies.Search)]
    [HttpGet("search")]
    [ProducesResponseType<ApiHttpResponse<SearchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<SearchDto>>> Search(string q, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new SearchQuery(q), cancellationToken), logger);

    /// <summary>How much of the income to give away, by the chosen method.</summary>
    [HttpPost("purification")]
    [ProducesResponseType<ApiHttpResponse<PurificationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<PurificationDto>>> CalculatePurification(PurificationBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new CalculatePurificationQuery(body), cancellationToken), logger);
}
