using MediatR;
using Meezan.Application.Features.Users.Common.Helpers;
using Meezan.Application.Features.Users.Queries.ExportData;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.HostingV1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.V1;

/// <summary>The user's own data as a file.</summary>
[ApiController]
[Route("api/v1/me/export")]
[Authorize]
public sealed class ExportController(IMediator mediator, ILogger<ExportController> logger) : ControllerBase
{
    /// <summary>A CSV of the chosen parts: expenses, commitments, savings, profile, separated by commas.</summary>
    [HttpGet]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> Get(string? parts, CancellationToken cancellationToken)
    {
        var response = await mediator.Send(new ExportDataQuery(ExportParts.Parse(parts)), cancellationToken);
        return response.IsSuccess ? File(response.Data!, "text/csv; charset=utf-8", "meezan.csv") : this.Refuse(response, logger);
    }
}
