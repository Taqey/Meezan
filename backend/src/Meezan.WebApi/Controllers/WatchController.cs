using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Dashboard.Common.Dtos;
using Meezan.Application.Features.Dashboard.Queries.GetNotices;
using Meezan.Application.Features.Watchlist.Commands.AddAlert;
using Meezan.Application.Features.Watchlist.Commands.AddFavourite;
using Meezan.Application.Features.Watchlist.Commands.DeleteAlert;
using Meezan.Application.Features.Watchlist.Commands.DeleteFavourite;
using Meezan.Application.Features.Watchlist.Commands.SwitchAlert;
using Meezan.Application.Features.Watchlist.Common.Dtos;
using Meezan.Application.Features.Watchlist.Queries.GetAlerts;
using Meezan.Application.Features.Watchlist.Queries.GetFavouriteDividends;
using Meezan.Application.Features.Watchlist.Queries.GetFavourites;
using Meezan.WebApi.Requests;
using Meezan.WebApi.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers;

/// <summary>Favourites, alerts and notices.</summary>
[ApiController]
[Route("api/v1")]
[Produces("application/json")]
[Authorize]
public sealed class WatchController(IMediator mediator, ILogger<WatchController> logger) : ControllerBase
{
    /// <summary>Saved stocks and funds.</summary>
    [HttpGet("favourites")]
    [ProducesResponseType<ApiHttpResponse<IReadOnlyList<FavouriteDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<IReadOnlyList<FavouriteDto>>>> GetFavourites(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetFavouritesQuery(), cancellationToken), logger);

    /// <summary>Coming dividends of the saved stocks, nearest first.</summary>
    [HttpGet("favourites/dividends")]
    [ProducesResponseType<ApiHttpResponse<IReadOnlyList<FavouriteDividendDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<IReadOnlyList<FavouriteDividendDto>>>> GetFavouriteDividends(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetFavouriteDividendsQuery(), cancellationToken), logger);

    /// <summary>Saves one.</summary>
    [HttpPost("favourites")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> AddFavourite(WatchBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new AddFavouriteCommand(body), cancellationToken), logger);

    /// <summary>Removes one.</summary>
    [HttpDelete("favourites/{kind}/{code}")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> DeleteFavourite(FavouriteKind kind, string code, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new DeleteFavouriteCommand(kind, code), cancellationToken), logger);

    /// <summary>The user's alerts.</summary>
    [HttpGet("alerts")]
    [ProducesResponseType<ApiHttpResponse<IReadOnlyList<AlertDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<IReadOnlyList<AlertDto>>>> GetAlerts(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetAlertsQuery(), cancellationToken), logger);

    /// <summary>Adds an alert.</summary>
    [HttpPost("alerts")]
    [ProducesResponseType<ApiHttpResponse<IdDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<IdDto>>> AddAlert(AlertBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new AddAlertCommand(body), cancellationToken), logger);

    /// <summary>Turns an alert on or off.</summary>
    [HttpPut("alerts/{id:long}")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> SwitchAlert(long id, AlertSwitchBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new SwitchAlertCommand(id, body.IsOn), cancellationToken), logger);

    /// <summary>Deletes an alert.</summary>
    [HttpDelete("alerts/{id:long}")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> DeleteAlert(long id, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new DeleteAlertCommand(id), cancellationToken), logger);

    /// <summary>What is worth knowing now.</summary>
    [HttpGet("notices")]
    [ProducesResponseType<ApiHttpResponse<IReadOnlyList<NoticeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<IReadOnlyList<NoticeDto>>>> GetNotices(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetNoticesQuery(), cancellationToken), logger);
}
