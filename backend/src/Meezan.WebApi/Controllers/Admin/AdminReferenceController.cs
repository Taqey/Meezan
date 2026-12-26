using MediatR;
using Meezan.Application.Features.Settings.Commands.UpdateAssumption;
using Meezan.Application.Features.Settings.Commands.UpdateGold;
using Meezan.Application.Features.Settings.Queries.GetReference;
using Meezan.WebApi.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Admin;

/// <summary>Rates and gold prices that the calculations start from.</summary>
[ApiController]
[Route("api/v1/admin/reference")]
[Produces("application/json")]
[Authorize(Roles = AdminRole.Any)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status403Forbidden)]
public sealed class AdminReferenceController(IMediator mediator, ILogger<AdminReferenceController> logger) : ControllerBase
{
    /// <summary>Every rate and gold price with its source and date.</summary>
    [HttpGet]
    [ProducesResponseType<ApiHttpResponse<AdminReferenceDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<AdminReferenceDto>>> GetReference(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetReferenceQuery(), cancellationToken), logger);

    /// <summary>Changes a rate.</summary>
    [HttpPut("assumptions/{key}")]
    [Authorize(Roles = AdminRole.MarketWrite)]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> UpdateAssumption(string key, SaveAssumptionBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new UpdateAssumptionCommand(key, body), cancellationToken), logger);

    /// <summary>Changes the price of a gram of 21 karat gold.</summary>
    [HttpPut("gold/{karat:int}")]
    [Authorize(Roles = AdminRole.MarketWrite)]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpMessageResponse>> UpdateGold(int karat, SaveGoldBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new UpdateGoldCommand(karat, body), cancellationToken), logger);
}
