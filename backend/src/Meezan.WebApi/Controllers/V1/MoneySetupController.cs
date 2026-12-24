using MediatR;
using Meezan.Application.Features.Income.Commands.UpdateIncomeSources;
using Meezan.Application.Features.Income.Commands.UpdateSetup;
using Meezan.Application.Features.Income.Common.Dtos;
using Meezan.Application.Features.Income.Queries.GetIncomeSources;
using Meezan.Application.Features.Income.Queries.GetSetup;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.HostingV1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.V1;

/// <summary>Income and the basic money questions.</summary>
[ApiController]
[Route("api/v1/money")]
[Produces("application/json")]
[Authorize]
public sealed class MoneySetupController(IMediator mediator, ILogger<MoneySetupController> logger) : ControllerBase
{
    /// <summary>The answers so far and the questions still open.</summary>
    [HttpGet("setup")]
    [ProducesResponseType<ApiHttpResponse<MoneySetupDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<MoneySetupDto>>> GetSetup(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetSetupQuery(), cancellationToken), logger);

    /// <summary>Saves the answers that were sent.</summary>
    [HttpPut("setup")]
    [ProducesResponseType<ApiHttpResponse<MoneySetupDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<MoneySetupDto>>> UpdateSetup(MoneySetupBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new UpdateSetupCommand(body), cancellationToken), logger);

    /// <summary>Usual income by kind.</summary>
    [HttpGet("income-sources")]
    [ProducesResponseType<ApiHttpResponse<IReadOnlyList<IncomeSourceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<IReadOnlyList<IncomeSourceDto>>>> GetIncomeSources(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetIncomeSourcesQuery(), cancellationToken), logger);

    /// <summary>Replaces the income sources.</summary>
    [HttpPut("income-sources")]
    [ProducesResponseType<ApiHttpResponse<IReadOnlyList<IncomeSourceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<IReadOnlyList<IncomeSourceDto>>>> UpdateIncomeSources(IReadOnlyList<IncomeSourceDto> body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new UpdateIncomeSourcesCommand(body), cancellationToken), logger);
}
