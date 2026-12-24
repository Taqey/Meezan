using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Stocks.Commands.CreateStock;
using Meezan.Application.Features.Stocks.Commands.ImportGrowth;
using Meezan.Application.Features.Stocks.Commands.SetActive;
using Meezan.Application.Features.Stocks.Commands.UpdateNumbers;
using Meezan.Application.Features.Stocks.Commands.UpdateStock;
using Meezan.Application.Features.Stocks.Common.Dtos;
using Meezan.Application.Features.Stocks.Queries.GetAdminSectors;
using Meezan.Application.Features.Stocks.Queries.GetAdminStock;
using Meezan.Application.Features.Stocks.Queries.GetAdminStocks;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.HostingV1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.V1.Admin;

/// <summary>Stocks and sectors, for the admin.</summary>
[ApiController]
[Route("api/v1/admin")]
[Produces("application/json")]
[Authorize(Roles = AdminRole.Name)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status403Forbidden)]
public sealed class AdminStocksController(IMediator mediator, ILogger<AdminStocksController> logger) : ControllerBase
{
    /// <summary>Stocks by ticker. Filter by what needs attention: inactive, noPrice or stale.</summary>
    [HttpGet("stocks")]
    [ProducesResponseType<ApiHttpResponse<PageDto<AdminStockRowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PageDto<AdminStockRowDto>>>> GetStocks([FromQuery] GetAdminStocksQuery query, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(query, cancellationToken), logger);

    /// <summary>Everything editable on one stock.</summary>
    [HttpGet("stocks/{ticker}")]
    [ProducesResponseType<ApiHttpResponse<AdminStockDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<AdminStockDto>>> GetStock(string ticker, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetAdminStockQuery(ticker), cancellationToken), logger);

    /// <summary>Adds a listing.</summary>
    [HttpPost("stocks/{ticker}")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiHttpMessageResponse>> Create(string ticker, SaveStockBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new CreateStockCommand(ticker, body), cancellationToken), logger);

    /// <summary>Names, sector, currency and logo.</summary>
    [HttpPut("stocks/{ticker}")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> Update(string ticker, SaveStockBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new UpdateStockCommand(ticker, body), cancellationToken), logger);

    /// <summary>Price and accounts typed by hand. Ratios, fair value and levels follow.</summary>
    [HttpPatch("stocks/{ticker}/numbers")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> UpdateNumbers(string ticker, StockNumbersBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new UpdateNumbersCommand(ticker, body), cancellationToken), logger);

    /// <summary>Hides up to 50 stocks, or brings them back.</summary>
    [HttpPut("stocks/active")]
    [ProducesResponseType<ApiHttpResponse<BulkResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<BulkResultDto>>> SetActive(SetActiveBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new SetActiveCommand(body), cancellationToken), logger);

    /// <summary>Earnings and revenue growth from a file, up to 500 rows.</summary>
    [HttpPut("stocks/growth")]
    [ProducesResponseType<ApiHttpResponse<BulkResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<BulkResultDto>>> ImportGrowth(ImportGrowthBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new ImportGrowthCommand(body), cancellationToken), logger);

    /// <summary>Sectors with the number of their active stocks.</summary>
    [HttpGet("sectors")]
    [ProducesResponseType<ApiHttpResponse<IReadOnlyList<AdminSectorDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<IReadOnlyList<AdminSectorDto>>>> GetSectors(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetAdminSectorsQuery(), cancellationToken), logger);
}
