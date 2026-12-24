using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Income.Commands.AddPayment;
using Meezan.Application.Features.Income.Commands.DeletePayment;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.HostingV1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.V1;

/// <summary>Money that arrived.</summary>
[ApiController]
[Route("api/v1/money/payments")]
[Produces("application/json")]
[Authorize]
public sealed class PaymentsController(IMediator mediator, ILogger<PaymentsController> logger) : ControllerBase
{
    /// <summary>Records money that arrived. A salary, a job or an owner's draw starts a new month.</summary>
    [HttpPost]
    [ProducesResponseType<ApiHttpResponse<MoneyWriteResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<MoneyWriteResultDto>>> Add(PaymentBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new AddPaymentCommand(body), cancellationToken), logger);

    /// <summary>Takes back the latest payment with the month it started.</summary>
    [HttpDelete("{id:long}")]
    [ProducesResponseType<ApiHttpResponse<MoneyWriteResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiHttpResponse<MoneyWriteResultDto>>> Undo(long id, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new DeletePaymentCommand(id), cancellationToken), logger);
}
