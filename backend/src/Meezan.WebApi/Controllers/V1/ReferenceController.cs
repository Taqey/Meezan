using MediatR;
using Meezan.Application.V1.Assistant.Queries.GetAssumptions;
using Meezan.Application.V1.Contracts.Account;
using Meezan.Application.V1.Contracts.Assistant;
using Meezan.Application.V1.Support.Queries.GetLegal;
using Meezan.Domain.App;
using Meezan.Infrastructure.CachingV1.OutputCaching;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.HostingV1;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Logging;

namespace Meezan.WebApi.Controllers.V1;

/// <summary>Public texts and numbers.</summary>
[ApiController]
[Route("api/v1")]
[Produces("application/json")]
public sealed class ReferenceController(IMediator mediator, ILogger<ReferenceController> logger) : ControllerBase
{
    /// <summary>Inflation, expected returns and the gold price.</summary>
    [OutputCache(PolicyName = OutputCachePolicies.Assumptions)]
    [HttpGet("assumptions")]
    [ProducesResponseType<ApiHttpResponse<AssumptionsDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<AssumptionsDto>>> GetAssumptions(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetAssumptionsQuery(), cancellationToken), logger);

    /// <summary>Terms or privacy policy, newest version.</summary>
    [OutputCache(PolicyName = OutputCachePolicies.Legal)]
    [HttpGet("legal/{kind}")]
    [ProducesResponseType<ApiHttpResponse<LegalDocumentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<LegalDocumentDto>>> GetLegal(LegalKind kind, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetLegalQuery(kind), cancellationToken), logger);
}
