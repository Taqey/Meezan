using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Market.Common.Dtos;
using Meezan.Application.Features.Market.Queries.GetChart;
using Meezan.Application.Features.Shariah.Queries.GetStockShariah;
using Meezan.Application.Features.Stocks.Common.Dtos;
using Meezan.Application.Features.Stocks.Queries.GetSectorMedians;
using Meezan.Application.Features.Stocks.Queries.GetStock;
using Meezan.Application.Features.Stocks.Queries.GetStockFacets;
using Meezan.Application.Features.Stocks.Queries.GetStocks;
using Meezan.Application.Features.Watchlist.Common.Dtos;
using Meezan.Infrastructure.CachingV1.OutputCaching;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.HostingV1;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Meezan.WebApi.Controllers.V1;

/// <summary>Stocks: lists, details, charts and Shariah verdicts. Never a recommendation.</summary>
[ApiController]
[Route("api/v1/market/stocks")]
[Produces("application/json")]
public sealed class StocksController(IMediator mediator, ILogger<StocksController> logger) : ControllerBase
{
    /// <summary>Stocks, filtered and sorted.</summary>
    [OutputCache(PolicyName = OutputCachePolicies.Stocks)]
    [HttpGet]
    [ProducesResponseType<ApiHttpResponse<PageDto<StockRowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PageDto<StockRowDto>>>> GetList([FromQuery] StockQuery query, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetStocksQuery(query), cancellationToken), logger);

    /// <summary>How many stocks each filter would leave.</summary>
    [OutputCache(PolicyName = OutputCachePolicies.Stocks)]
    [HttpGet("facets")]
    [ProducesResponseType<ApiHttpResponse<StockFacetsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<StockFacetsDto>>> GetFacets([FromQuery] StockQuery query, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetStockFacetsQuery(query), cancellationToken), logger);

    /// <summary>One stock.</summary>
    [OutputCache(PolicyName = OutputCachePolicies.Stock)]
    [HttpGet("{ticker}")]
    [ProducesResponseType<ApiHttpResponse<StockDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<StockDetailDto>>> Get(string ticker, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetStockQuery(ticker), cancellationToken), logger);

    /// <summary>At most 250 prices.</summary>
    [OutputCache(PolicyName = OutputCachePolicies.StockHistory)]
    [HttpGet("{ticker}/chart")]
    [ProducesResponseType<ApiHttpResponse<ChartDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<ChartDto>>> GetChart(string ticker, ChartRange range = ChartRange.Year, CancellationToken cancellationToken = default) =>
        this.Reply(await mediator.Send(new GetChartQuery(FavouriteKind.Stock, ticker, range), cancellationToken), logger);

    /// <summary>The verdict, who gave it, and the standards.</summary>
    [OutputCache(PolicyName = OutputCachePolicies.StockShariah)]
    [HttpGet("{ticker}/shariah")]
    [ProducesResponseType<ApiHttpResponse<ShariahReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<ShariahReportDto>>> GetShariah(string ticker, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetStockShariahQuery(ticker), cancellationToken), logger);

    /// <summary>The middle P/E, PEG and P/B of the stock's sector.</summary>
    [OutputCache(PolicyName = OutputCachePolicies.Stocks)]
    [HttpGet("{ticker}/sector-medians")]
    [ProducesResponseType<ApiHttpResponse<SectorMediansDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<SectorMediansDto>>> GetSectorMedians(string ticker, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetSectorMediansQuery(ticker), cancellationToken), logger);
}
