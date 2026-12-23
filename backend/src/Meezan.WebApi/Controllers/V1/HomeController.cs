using MediatR;
using Meezan.Application.V1.Contracts.Money;
using Meezan.Application.V1.Money.Queries.GetHome;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.HostingV1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.V1;

/// <summary>The first screen of the app.</summary>
[ApiController]
[Route("api/v1/home")]
[Produces("application/json")]
[Authorize]
public sealed class HomeController(IMediator mediator, ILogger<HomeController> logger) : ControllerBase
{
    /// <summary>Everything the first screen shows, in one answer.</summary>
    [HttpGet]
    [ProducesResponseType<ApiHttpResponse<HomeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<HomeDto>>> Get(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetHomeQuery(), cancellationToken), logger);
}
