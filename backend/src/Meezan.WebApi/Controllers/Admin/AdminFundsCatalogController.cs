using MediatR;
using Meezan.Application.Features.Funds.Categories.Commands.CreateFundCategory;
using Meezan.Application.Features.Funds.Categories.Commands.DeleteFundCategory;
using Meezan.Application.Features.Funds.Categories.Commands.ExcludeFundFromCategory;
using Meezan.Application.Features.Funds.Categories.Commands.IncludeFundInCategory;
using Meezan.Application.Features.Funds.Categories.Commands.MergeFundCategories;
using Meezan.Application.Features.Funds.Categories.Commands.ResetCategoryOverrides;
using Meezan.Application.Features.Funds.Categories.Commands.ResetFundCategoryOverride;
using Meezan.Application.Features.Funds.Categories.Commands.RestoreFundCategory;
using Meezan.Application.Features.Funds.Categories.Commands.UpdateFundCategory;
using Meezan.Application.Features.Funds.Categories.Queries.GetAllCategories;
using Meezan.Application.Features.Funds.Categories.Queries.GetCategoryById;
using Meezan.Application.Features.Funds.Categories.Queries.GetCategoryChanges;
using Meezan.Application.Features.Funds.Categories.Queries.GetCategoryFunds;
using Meezan.Application.Features.Funds.Categories.Queries.GetFundCategoryOverrides;
using Meezan.Application.Features.Funds.Categories.Queries.GetFundCategoryStatus;
using Meezan.Application.Features.Funds.Classification.Commands.ResetFundOverrides;
using Meezan.Application.Features.Funds.Details.Commands.UpdateAdminFundDetails;
using Meezan.Application.Features.Funds.Details.Queries.GetAdminFundById;
using Meezan.Application.Features.Funds.Listing.Queries.GetAdminFunds;
using Meezan.Domain.Entities;
using Meezan.WebApi.Common;
using Meezan.WebApi.Contracts.AdminFunds;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Admin;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/admin/funds")]
public class AdminFundsCatalogController : ControllerBase
{
    private readonly ISender _sender;

    public AdminFundsCatalogController(ISender sender) => _sender = sender;

    [HttpGet("categories")]
    [ProducesResponseType(typeof(List<FundCategory>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllCategories([FromQuery] bool includeDeleted = false, CancellationToken cancellationToken = default)
        => (await _sender.Send(new GetAllCategoriesQuery(includeDeleted), cancellationToken)).ToActionResult();

    [HttpGet("categories/{id:int}")]
    [ProducesResponseType(typeof(FundCategory), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCategory(int id, CancellationToken cancellationToken = default)
    {
        var result = await _sender.Send(new GetCategoryByIdQuery(id), cancellationToken);
        if (result.IsSuccess && result.Value == null) return NotFound();
        return result.ToActionResult();
    }

    [HttpPost("categories")]
    [ProducesResponseType(typeof(FundCategory), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var cmd = new CreateFundCategoryCommand
        {
            NameAr = request.NameAr,
            NameEn = request.NameEn,
            Slug = request.Slug,
            Icon = request.Icon,
            Color = request.Color,
            IsAutoDerived = request.IsAutoDerived,
            IsIndexTracking = request.IsIndexTracking,
            AutoRuleJson = request.AutoRuleJson,
            IsVisible = request.IsVisible,
            DisplayOrder = request.DisplayOrder
        };
        return (await _sender.Send(cmd, cancellationToken)).ToActionResult();
    }

    [HttpPatch("categories/{id:int}")]
    [ProducesResponseType(typeof(FundCategory), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var cmd = new UpdateFundCategoryCommand
        {
            Id = id,
            NameAr = request.NameAr,
            NameEn = request.NameEn,
            Slug = request.Slug,
            Icon = request.Icon,
            Color = request.Color,
            IsIndexTracking = request.IsIndexTracking,
            IsVisible = request.IsVisible,
            DisplayOrder = request.DisplayOrder,
            AutoRuleJson = request.AutoRuleJson
        };
        return (await _sender.Send(cmd, cancellationToken)).ToActionResult();
    }

    [HttpDelete("categories/{id:int}")]
    [ProducesResponseType(typeof(DeleteFundCategoryResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteCategory(int id, [FromQuery] bool confirm = false, CancellationToken cancellationToken = default)
        => (await _sender.Send(new DeleteFundCategoryCommand(id, confirm), cancellationToken)).ToActionResult();

    [HttpPost("categories/{id:int}/restore")]
    [ProducesResponseType(typeof(FundCategory), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RestoreCategory(int id, CancellationToken cancellationToken = default)
        => (await _sender.Send(new RestoreFundCategoryCommand(id), cancellationToken)).ToActionResult();

    [HttpPost("categories/merge")]
    [ProducesResponseType(typeof(MergeFundCategoriesResultDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> MergeCategories([FromBody] MergeCategoriesRequest request, CancellationToken cancellationToken = default)
        => (await _sender.Send(new MergeFundCategoriesCommand(request.SourceCategoryId, request.TargetCategoryId), cancellationToken)).ToActionResult();

    [HttpGet("funds/{fundId:int}/categories")]
    [ProducesResponseType(typeof(List<FundCategoryStatusDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFundCategories(int fundId, CancellationToken cancellationToken = default)
    {
        var result = await _sender.Send(new GetFundCategoryStatusQuery(fundId), cancellationToken);
        if (result.IsSuccess && result.Value == null) return NotFound();
        return result.ToActionResult();
    }

    [HttpPost("funds/{fundId:int}/categories/{categoryId:int}/include")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> IncludeFundInCategory(int fundId, int categoryId, CancellationToken cancellationToken = default)
        => (await _sender.Send(new IncludeFundInCategoryCommand(fundId, categoryId), cancellationToken)).ToActionResult();

    [HttpPost("funds/{fundId:int}/categories/{categoryId:int}/exclude")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ExcludeFundFromCategory(int fundId, int categoryId, CancellationToken cancellationToken = default)
        => (await _sender.Send(new ExcludeFundFromCategoryCommand(fundId, categoryId), cancellationToken)).ToActionResult();

    [HttpDelete("funds/{fundId:int}/categories/{categoryId:int}/override")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ResetFundCategoryOverride(int fundId, int categoryId, CancellationToken cancellationToken = default)
        => (await _sender.Send(new ResetFundCategoryOverrideCommand(fundId, categoryId), cancellationToken)).ToActionResult();

    [HttpGet("funds/{fundId:int}/category-overrides")]
    [ProducesResponseType(typeof(List<FundCategoryOverride>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFundCategoryOverrides(int fundId, CancellationToken cancellationToken = default)
        => (await _sender.Send(new GetFundCategoryOverridesQuery(fundId), cancellationToken)).ToActionResult();

    [HttpGet("categories/{id:int}/funds")]
    [ProducesResponseType(typeof(CategoryFundsResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCategoryFunds(
        int id,
        [FromQuery] string? search,
        [FromQuery] string? source,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
        => (await _sender.Send(new GetCategoryFundsQuery(id, search, source, page, pageSize), cancellationToken)).ToActionResult();

    [HttpDelete("funds/{fundId:int}/overrides")]
    [ProducesResponseType(typeof(ResetFundOverridesResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ResetFundOverrides(int fundId, CancellationToken cancellationToken = default)
        => (await _sender.Send(new ResetFundOverridesCommand(fundId), cancellationToken)).ToActionResult();

    [HttpDelete("categories/{id:int}/overrides")]
    [ProducesResponseType(typeof(ResetCategoryOverridesResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ResetCategoryOverrides(int id, CancellationToken cancellationToken = default)
        => (await _sender.Send(new ResetCategoryOverridesCommand(id), cancellationToken)).ToActionResult();

    [HttpGet("category-changes")]
    [ProducesResponseType(typeof(CategoryChangesResultDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCategoryChanges(
        [FromQuery] int? fundId,
        [FromQuery] int? categoryId,
        [FromQuery] CategoryChangeAction? action,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
        => (await _sender.Send(new GetCategoryChangesQuery(fundId, categoryId, action, fromDate, toDate, page, pageSize), cancellationToken)).ToActionResult();

    [HttpGet("funds")]
    [ProducesResponseType(typeof(AdminFundsResultDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllFunds(
        [FromQuery] string? search,
        [FromQuery] string? type,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
        => (await _sender.Send(new GetAdminFundsQuery(search, type, page, pageSize), cancellationToken)).ToActionResult();

    [HttpGet("funds/{id:int}")]
    [ProducesResponseType(typeof(Fund), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetFund(int id, CancellationToken cancellationToken = default)
    {
        var result = await _sender.Send(new GetAdminFundByIdQuery(id), cancellationToken);
        if (result.IsSuccess && result.Value == null) return NotFound();
        return result.ToActionResult();
    }

    [HttpPatch("funds/{id:int}")]
    [ProducesResponseType(typeof(Fund), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateFundDetails(
        int id,
        [FromBody] UpdateAdminFundDetailsRequest request,
        CancellationToken cancellationToken = default)
    {
        var cmd = new UpdateAdminFundDetailsCommand
        {
            Id = id,
            NameAr = request.NameAr,
            DisplayName = request.DisplayName,
            DescriptionAr = request.DescriptionAr
        };
        return (await _sender.Send(cmd, cancellationToken)).ToActionResult();
    }
}
