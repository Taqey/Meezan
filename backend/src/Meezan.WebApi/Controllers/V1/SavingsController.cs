using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Savings.Commands.AddSavings;
using Meezan.Application.Features.Savings.Commands.Cover;
using Meezan.Application.Features.Savings.Commands.DeleteSavings;
using Meezan.Application.Features.Savings.Commands.TransferToSavings;
using Meezan.Application.Features.Savings.Commands.UndoMovement;
using Meezan.Application.Features.Savings.Commands.UpdateSavings;
using Meezan.Application.Features.Savings.Common.Dtos;
using Meezan.Application.Features.Savings.Queries.GetSavings;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.HostingV1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.V1;

/// <summary>Savings and the movements between them and the money in hand.</summary>
[ApiController]
[Route("api/v1/money")]
[Produces("application/json")]
[Authorize]
public sealed class SavingsController(IMediator mediator, ILogger<SavingsController> logger) : ControllerBase
{
    /// <summary>Savings by kind.</summary>
    [HttpGet("savings")]
    [ProducesResponseType<ApiHttpResponse<IReadOnlyList<SavingsDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<IReadOnlyList<SavingsDto>>>> Get(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetSavingsQuery(), cancellationToken), logger);

    /// <summary>Adds savings.</summary>
    [HttpPost("savings")]
    [ProducesResponseType<ApiHttpResponse<IdDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<IdDto>>> Add(SavingsBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new AddSavingsCommand(body), cancellationToken), logger);

    /// <summary>Changes savings.</summary>
    [HttpPut("savings/{id:long}")]
    [ProducesResponseType<ApiHttpResponse<IdDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<IdDto>>> Update(long id, SavingsBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new UpdateSavingsCommand(id, body), cancellationToken), logger);

    /// <summary>Removes savings.</summary>
    [HttpDelete("savings/{id:long}")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> Delete(long id, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new DeleteSavingsCommand(id), cancellationToken), logger);

    /// <summary>Moves money in hand to savings.</summary>
    [HttpPost("savings/transfer")]
    [ProducesResponseType<ApiHttpResponse<MoneyWriteResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<MoneyWriteResultDto>>> Transfer(TransferBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new TransferToSavingsCommand(body), cancellationToken), logger);

    /// <summary>Covers an overspend.</summary>
    [HttpPost("cover")]
    [ProducesResponseType<ApiHttpResponse<MoneyWriteResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ApiHttpResponse<MoneyWriteResultDto>>> Cover(CoverBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new CoverCommand(body), cancellationToken), logger);

    /// <summary>Takes a movement back.</summary>
    [HttpDelete("movements/{id:long}")]
    [ProducesResponseType<ApiHttpResponse<MoneyWriteResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiHttpResponse<MoneyWriteResultDto>>> UndoMovement(long id, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new UndoMovementCommand(id), cancellationToken), logger);
}
