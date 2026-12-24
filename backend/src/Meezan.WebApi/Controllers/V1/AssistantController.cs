using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Assistant.Commands.AddPurchase;
using Meezan.Application.Features.Assistant.Commands.DeleteDecision;
using Meezan.Application.Features.Assistant.Commands.SaveDecision;
using Meezan.Application.Features.Assistant.Commands.UpdateAssessment;
using Meezan.Application.Features.Assistant.Commands.UpdatePlan;
using Meezan.Application.Features.Assistant.Common.Dtos;
using Meezan.Application.Features.Assistant.Queries.GetAssessment;
using Meezan.Application.Features.Assistant.Queries.GetAssistant;
using Meezan.Application.Features.Assistant.Queries.GetBucketFunds;
using Meezan.Application.Features.Assistant.Queries.GetDecisions;
using Meezan.Application.Features.Assistant.Queries.GetEmergency;
using Meezan.Application.Features.Assistant.Queries.GetGap;
using Meezan.Application.Features.Assistant.Queries.GetHealth;
using Meezan.Application.Features.Assistant.Queries.GetPlan;
using Meezan.Application.Features.Funds.Common.Dtos;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.Contracts.V1;
using Meezan.WebApi.HostingV1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.V1;

/// <summary>The next step, the emergency fund, health and the investing plan.</summary>
[ApiController]
[Route("api/v1/assistant")]
[Produces("application/json")]
[Authorize]
public sealed class AssistantController(IMediator mediator, ILogger<AssistantController> logger) : ControllerBase
{
    /// <summary>One thing to do now, and the path.</summary>
    [HttpGet]
    [ProducesResponseType<ApiHttpResponse<AssistantDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<AssistantDto>>> Get(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetAssistantQuery(), cancellationToken), logger);

    /// <summary>The emergency fund.</summary>
    [HttpGet("emergency")]
    [ProducesResponseType<ApiHttpResponse<EmergencyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<EmergencyDto>>> GetEmergency(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetEmergencyQuery(), cancellationToken), logger);

    /// <summary>The monthly shortfall.</summary>
    [HttpGet("gap")]
    [ProducesResponseType<ApiHttpResponse<GapDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<GapDto>>> GetGap(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetGapQuery(), cancellationToken), logger);

    /// <summary>Financial health out of 100.</summary>
    [HttpGet("health")]
    [ProducesResponseType<ApiHttpResponse<HealthDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<HealthDto>>> GetHealth(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetHealthQuery(), cancellationToken), logger);

    /// <summary>The answers so far.</summary>
    [HttpGet("assessment")]
    [ProducesResponseType<ApiHttpResponse<AssessmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<AssessmentDto>>> GetAssessment(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetAssessmentQuery(), cancellationToken), logger);

    /// <summary>Saves some answers.</summary>
    [HttpPut("assessment")]
    [ProducesResponseType<ApiHttpResponse<AssessmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<AssessmentDto>>> UpdateAssessment(AssessmentBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new UpdateAssessmentCommand(body.Answers), cancellationToken), logger);

    /// <summary>Percentages by kind of fund.</summary>
    [HttpGet("plan")]
    [ProducesResponseType<ApiHttpResponse<InvestmentPlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<InvestmentPlanDto>>> GetPlan(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetPlanQuery(), cancellationToken), logger);

    /// <summary>The amounts and the way the user chose.</summary>
    [HttpPut("plan")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> UpdatePlan(PlanAmountsBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new UpdatePlanCommand(body), cancellationToken), logger);

    /// <summary>The first fund of a bucket and five alternatives.</summary>
    [HttpGet("funds/{bucket}")]
    [ProducesResponseType<ApiHttpResponse<IReadOnlyList<FundPickDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<IReadOnlyList<FundPickDto>>>> GetFunds(string bucket, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetBucketFundsQuery(bucket), cancellationToken), logger);

    /// <summary>Records something bought for the plan.</summary>
    [HttpPost("purchases")]
    [ProducesResponseType<ApiHttpResponse<IdDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<IdDto>>> AddPurchase(PurchaseBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new AddPurchaseCommand(body), cancellationToken), logger);

    /// <summary>Saved decisions, newest first.</summary>
    [HttpGet("decisions")]
    [ProducesResponseType<ApiHttpResponse<IReadOnlyList<SavedDecisionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<IReadOnlyList<SavedDecisionDto>>>> GetDecisions(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetDecisionsQuery(), cancellationToken), logger);

    /// <summary>Saves the numbers of a decision.</summary>
    [HttpPost("decisions")]
    [ProducesResponseType<ApiHttpResponse<IdDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<IdDto>>> SaveDecision(SaveDecisionBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new SaveDecisionCommand(body), cancellationToken), logger);

    /// <summary>Deletes a saved decision.</summary>
    [HttpDelete("decisions/{id:long}")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> DeleteDecision(long id, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new DeleteDecisionCommand(id), cancellationToken), logger);
}
