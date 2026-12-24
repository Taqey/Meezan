using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Dashboard.Commands.CloseMonth;
using Meezan.Application.Features.Dashboard.Common.Dtos;
using Meezan.Application.Features.Dashboard.Queries.GetMonth;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.HostingV1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.V1;

/// <summary>The running month.</summary>
[ApiController]
[Route("api/v1/money/month")]
[Produces("application/json")]
[Authorize]
public sealed class MonthController(IMediator mediator, ILogger<MonthController> logger) : ControllerBase
{
    /// <summary>What came in, went out and is left.</summary>
    [HttpGet]
    [ProducesResponseType<ApiHttpResponse<MonthSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<MonthSummaryDto>>> Get(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetMonthQuery(), cancellationToken), logger);

    /// <summary>Moves what is left to savings.</summary>
    [HttpPost("close")]
    [ProducesResponseType<ApiHttpResponse<MoneyWriteResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiHttpResponse<MoneyWriteResultDto>>> Close(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new CloseMonthCommand(), cancellationToken), logger);
}
