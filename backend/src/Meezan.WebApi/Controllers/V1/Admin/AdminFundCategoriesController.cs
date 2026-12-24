using MediatR;
using Meezan.Application.Features.Funds.Commands.AssignFunds;
using Meezan.Application.Features.Funds.Commands.CreateFundCategory;
using Meezan.Application.Features.Funds.Commands.DeleteFundCategory;
using Meezan.Application.Features.Funds.Commands.ReleaseFunds;
using Meezan.Application.Features.Funds.Commands.UpdateFundCategory;
using Meezan.Application.Features.Funds.Common.Dtos;
using Meezan.Application.Features.Funds.Queries.GetAdminFundCategories;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.HostingV1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.V1.Admin;

/// <summary>The one tree that sorts the funds.</summary>
[ApiController]
[Route("api/v1/admin/fund-categories")]
[Produces("application/json")]
[Authorize(Roles = AdminRole.Name)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status403Forbidden)]
public sealed class AdminFundCategoriesController(IMediator mediator, ILogger<AdminFundCategoriesController> logger) : ControllerBase
{
    /// <summary>Every category with the funds sitting on it.</summary>
    [HttpGet]
    [ProducesResponseType<ApiHttpResponse<IReadOnlyList<AdminFundCategoryDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<IReadOnlyList<AdminFundCategoryDto>>>> GetCategories(CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new GetAdminFundCategoriesQuery(), cancellationToken), logger);

    /// <summary>Adds a category.</summary>
    [HttpPost]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiHttpMessageResponse>> Create(CreateFundCategoryBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new CreateFundCategoryCommand(body), cancellationToken), logger);

    /// <summary>Renames, reorders or moves a category.</summary>
    [HttpPut("{slug}")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> Update(string slug, SaveFundCategoryBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new UpdateFundCategoryCommand(slug, body), cancellationToken), logger);

    /// <summary>Deletes a category and moves what it holds, which also merges two.</summary>
    [HttpDelete("{slug}")]
    [ProducesResponseType<ApiHttpMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiHttpMessageResponse>> Delete(string slug, CancellationToken cancellationToken, string? moveTo = null) =>
        this.Reply(await mediator.Send(new DeleteFundCategoryCommand(slug, moveTo), cancellationToken), logger);

    /// <summary>Puts funds in a category by hand.</summary>
    [HttpPut("{slug}/funds")]
    [ProducesResponseType<ApiHttpResponse<ChangedCountDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<ChangedCountDto>>> Assign(string slug, FundCodesBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new AssignFundsCommand(slug, body.Codes), cancellationToken), logger);

    /// <summary>Gives funds back to the automatic choice.</summary>
    [HttpPost("release")]
    [ProducesResponseType<ApiHttpResponse<ChangedCountDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<ChangedCountDto>>> Release(FundCodesBody body, CancellationToken cancellationToken) =>
        this.Reply(await mediator.Send(new ReleaseFundsCommand(body.Codes), cancellationToken), logger);
}
