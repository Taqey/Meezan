using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Commitments.Commands.AddCommitment;
using Meezan.Application.Features.Commitments.Commands.DeleteCommitment;
using Meezan.Application.Features.Commitments.Commands.PayCommitment;
using Meezan.Application.Features.Commitments.Commands.ReceivePayout;
using Meezan.Application.Features.Commitments.Commands.SetAside;
using Meezan.Application.Features.Commitments.Commands.UndoCommitmentPayment;
using Meezan.Application.Features.Commitments.Commands.UndoSetAside;
using Meezan.Application.Features.Commitments.Commands.UpdateCommitment;
using Meezan.Application.Features.Commitments.Common.Dtos;
using Meezan.Application.Features.Commitments.Queries.GetCommitments;
using Meezan.WebApi.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Meezan.WebApi.Controllers;

/// <summary>Instalments, gam'eyas and dated expenses.</summary>
[ApiController]
[Route("api/v1/money/commitments")]
[Produces("application/json")]
[Authorize]
public sealed class CommitmentsController(IMediator mediator, ILogger<CommitmentsController> logger) : ControllerBase
{
    /// <summary>Everything known in advance, and what to set aside for it.</summary>
    [HttpGet]
    [ProducesResponseType<ApiHttpResponse<CommitmentsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<CommitmentsDto>>> Get(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetCommitmentsQuery(), cancellationToken), logger);

    /// <summary>Adds one.</summary>
    [HttpPost]
    [ProducesResponseType<ApiHttpResponse<IdDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<IdDto>>> Add(CommitmentBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new AddCommitmentCommand(body), cancellationToken), logger);

    /// <summary>Changes one.</summary>
    [HttpPut("{id:long}")]
    [ProducesResponseType<ApiHttpResponse<IdDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<IdDto>>> Update(long id, CommitmentBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new UpdateCommitmentCommand(id, body), cancellationToken), logger);

    /// <summary>Removes one; its past payments stay.</summary>
    [HttpDelete("{id:long}")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> Delete(long id, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new DeleteCommitmentCommand(id), cancellationToken), logger);

    /// <summary>Marks this month as paid.</summary>
    [HttpPost("{id:long}/payment")]
    [ProducesResponseType<ApiHttpResponse<MoneyWriteResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiHttpResponse<MoneyWriteResultDto>>> Pay(long id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] PayCommitmentBody? body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new PayCommitmentCommand(id, body?.Amount), cancellationToken), logger);

    /// <summary>Takes the mark back.</summary>
    [HttpDelete("{id:long}/payment")]
    [ProducesResponseType<ApiHttpResponse<MoneyWriteResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiHttpResponse<MoneyWriteResultDto>>> UndoPayment(long id, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new UndoCommitmentPaymentCommand(id), cancellationToken), logger);

    /// <summary>Puts this month's share aside.</summary>
    [HttpPost("{id:long}/set-aside")]
    [ProducesResponseType<ApiHttpResponse<MoneyWriteResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiHttpResponse<MoneyWriteResultDto>>> SetAside(long id, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new SetAsideCommand(id), cancellationToken), logger);

    /// <summary>Takes the share back.</summary>
    [HttpDelete("{id:long}/set-aside")]
    [ProducesResponseType<ApiHttpResponse<MoneyWriteResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiHttpResponse<MoneyWriteResultDto>>> UndoSetAside(long id, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new UndoSetAsideCommand(id), cancellationToken), logger);

    /// <summary>The gam'eya's payout goes to savings.</summary>
    [HttpPost("{id:long}/payout")]
    [ProducesResponseType<ApiHttpResponse<MoneyWriteResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiHttpResponse<MoneyWriteResultDto>>> ReceivePayout(long id, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new ReceivePayoutCommand(id), cancellationToken), logger);
}
