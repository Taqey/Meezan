using MediatR;
using Meezan.Application.Common.Models.Dto;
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
using Meezan.WebApi.Contracts.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Admin;

/// <summary>
/// Provides admin endpoints for managing fund categories, category overrides, and editable fund catalog details.
/// </summary>
[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/admin/funds")]
public class AdminFundsCatalogController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AdminFundsCatalogController> _logger;

    public AdminFundsCatalogController(
        IMediator mediator,
        ILogger<AdminFundsCatalogController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Returns all fund categories.
    /// </summary>
    /// <param name="includeDeleted">Whether to include soft-deleted categories.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated list of fund categories.</returns>
    /// <response code="200">Categories retrieved successfully.</response>
    [HttpGet("categories")]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<FundCategory>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<FundCategory>>>> GetAllCategories(
        [FromQuery] bool includeDeleted = false,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetAllCategoriesQuery(includeDeleted), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Get all fund categories failed | Reason={Reason} | TraceId={TraceId}", result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        var items = result.Data ?? new List<FundCategory>();
        return Ok(new ApiHttpResponse<PaginationDto<FundCategory>>(
            Message: items.Count == 0 ? "No categories found" : "Categories retrieved successfully",
            TraceId: traceId,
            Data: new PaginationDto<FundCategory>
            {
                TotalItems = items.Count,
                TotalPages = items.Count == 0 ? 0 : 1,
                Items = items
            }));
    }

    /// <summary>
    /// Returns a single fund category by ID.
    /// </summary>
    /// <param name="id">Category identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Fund category details.</returns>
    /// <response code="200">Category retrieved successfully.</response>
    /// <response code="404">Category not found.</response>
    [HttpGet("categories/{id:int}")]
    [ProducesResponseType(typeof(ApiHttpResponse<FundCategory>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<FundCategory>>> GetCategory(
        int id,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetCategoryByIdQuery(id), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Get category failed | Id={Id} | Reason={Reason} | TraceId={TraceId}", id, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        if (result.Data == null)
        {
            _logger.LogWarning("Fund category not found | Id={Id} | TraceId={TraceId}", id, traceId);
            return NotFound(new ApiErrorResponse("Category not found.", traceId));
        }

        return Ok(new ApiHttpResponse<FundCategory>("Category retrieved successfully", traceId, result.Data));
    }

    /// <summary>
    /// Creates a new fund category.
    /// </summary>
    /// <param name="request">Category creation payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Created fund category.</returns>
    /// <response code="200">Category created successfully.</response>
    /// <response code="400">Invalid category payload.</response>
    [HttpPost("categories")]
    [ProducesResponseType(typeof(ApiHttpResponse<FundCategory>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<FundCategory>>> CreateCategory(
        [FromBody] CreateCategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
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
        var result = await _mediator.Send(cmd, cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Create category failed | Slug={Slug} | Reason={Reason} | TraceId={TraceId}", request.Slug, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<FundCategory>("Category created successfully", traceId, result.Data));
    }

    /// <summary>
    /// Updates an existing fund category.
    /// </summary>
    /// <param name="id">Category identifier.</param>
    /// <param name="request">Updated category payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Updated fund category.</returns>
    /// <response code="200">Category updated successfully.</response>
    /// <response code="404">Category not found.</response>
    [HttpPatch("categories/{id:int}")]
    [ProducesResponseType(typeof(ApiHttpResponse<FundCategory>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<FundCategory>>> UpdateCategory(
        int id,
        [FromBody] UpdateCategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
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
        var result = await _mediator.Send(cmd, cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Update category failed | Id={Id} | Reason={Reason} | TraceId={TraceId}", id, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<FundCategory>("Category updated successfully", traceId, result.Data));
    }

    /// <summary>
    /// Deletes or previews deletion of a fund category.
    /// </summary>
    /// <param name="id">Category identifier.</param>
    /// <param name="confirm">Must be true to execute deletion.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Delete preview or execution result.</returns>
    /// <response code="200">Category deletion processed successfully.</response>
    /// <response code="404">Category not found.</response>
    [HttpDelete("categories/{id:int}")]
    [ProducesResponseType(typeof(ApiHttpResponse<DeleteFundCategoryResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<DeleteFundCategoryResultDto>>> DeleteCategory(
        int id,
        [FromQuery] bool confirm = false,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new DeleteFundCategoryCommand(id, confirm), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Delete category failed | Id={Id} | Reason={Reason} | TraceId={TraceId}", id, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<DeleteFundCategoryResultDto>("Category deletion processed successfully", traceId, result.Data));
    }

    /// <summary>
    /// Restores a previously soft-deleted fund category.
    /// </summary>
    /// <param name="id">Category identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Restored fund category.</returns>
    /// <response code="200">Category restored successfully.</response>
    /// <response code="404">Category not found.</response>
    [HttpPost("categories/{id:int}/restore")]
    [ProducesResponseType(typeof(ApiHttpResponse<FundCategory>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<FundCategory>>> RestoreCategory(
        int id,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new RestoreFundCategoryCommand(id), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Restore category failed | Id={Id} | Reason={Reason} | TraceId={TraceId}", id, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<FundCategory>("Category restored successfully", traceId, result.Data));
    }

    /// <summary>
    /// Merges one fund category into another target category.
    /// </summary>
    /// <param name="request">Source and target category IDs.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Merge operation summary.</returns>
    /// <response code="200">Categories merged successfully.</response>
    [HttpPost("categories/merge")]
    [ProducesResponseType(typeof(ApiHttpResponse<MergeFundCategoriesResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<MergeFundCategoriesResultDto>>> MergeCategories(
        [FromBody] MergeCategoriesRequest request,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new MergeFundCategoriesCommand(request.SourceCategoryId, request.TargetCategoryId), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Merge categories failed | Source={SourceId} | Target={TargetId} | Reason={Reason} | TraceId={TraceId}", request.SourceCategoryId, request.TargetCategoryId, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<MergeFundCategoriesResultDto>("Categories merged successfully", traceId, result.Data));
    }

    /// <summary>
    /// Returns category membership statuses for a specific fund.
    /// </summary>
    /// <param name="fundId">Fund identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated list of category statuses for the fund.</returns>
    /// <response code="200">Fund category statuses retrieved successfully.</response>
    /// <response code="404">Fund not found.</response>
    [HttpGet("funds/{fundId:int}/categories")]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<FundCategoryStatusDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<FundCategoryStatusDto>>>> GetFundCategories(
        int fundId,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetFundCategoryStatusQuery(fundId), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Get fund categories failed | FundId={FundId} | Reason={Reason} | TraceId={TraceId}", fundId, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        if (result.Data == null)
        {
            _logger.LogWarning("Fund not found when fetching categories | FundId={FundId} | TraceId={TraceId}", fundId, traceId);
            return NotFound(new ApiErrorResponse("Fund not found.", traceId));
        }

        return Ok(new ApiHttpResponse<PaginationDto<FundCategoryStatusDto>>(
            Message: result.Data.Count == 0 ? "No categories found for fund" : "Fund categories retrieved successfully",
            TraceId: traceId,
            Data: new PaginationDto<FundCategoryStatusDto>
            {
                TotalItems = result.Data.Count,
                TotalPages = result.Data.Count == 0 ? 0 : 1,
                Items = result.Data
            }));
    }

    /// <summary>
    /// Explicitly includes a fund in a category via manual override.
    /// </summary>
    /// <param name="fundId">Fund identifier.</param>
    /// <param name="categoryId">Category identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Confirmation message.</returns>
    /// <response code="200">Fund included in category successfully.</response>
    [HttpPost("funds/{fundId:int}/categories/{categoryId:int}/include")]
    [ProducesResponseType(typeof(ApiHttpMessageResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpMessageResponse>> IncludeFundInCategory(
        int fundId,
        int categoryId,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new IncludeFundInCategoryCommand(fundId, categoryId), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Include fund in category failed | FundId={FundId} | CategoryId={CategoryId} | Reason={Reason} | TraceId={TraceId}", fundId, categoryId, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpMessageResponse("Fund included in category successfully", traceId));
    }

    /// <summary>
    /// Explicitly excludes a fund from a category via manual override.
    /// </summary>
    /// <param name="fundId">Fund identifier.</param>
    /// <param name="categoryId">Category identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Confirmation message.</returns>
    /// <response code="200">Fund excluded from category successfully.</response>
    [HttpPost("funds/{fundId:int}/categories/{categoryId:int}/exclude")]
    [ProducesResponseType(typeof(ApiHttpMessageResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpMessageResponse>> ExcludeFundFromCategory(
        int fundId,
        int categoryId,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new ExcludeFundFromCategoryCommand(fundId, categoryId), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Exclude fund from category failed | FundId={FundId} | CategoryId={CategoryId} | Reason={Reason} | TraceId={TraceId}", fundId, categoryId, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpMessageResponse("Fund excluded from category successfully", traceId));
    }

    /// <summary>
    /// Resets a fund's manual override for a single category.
    /// </summary>
    /// <param name="fundId">Fund identifier.</param>
    /// <param name="categoryId">Category identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Confirmation message.</returns>
    /// <response code="200">Fund category override reset successfully.</response>
    [HttpDelete("funds/{fundId:int}/categories/{categoryId:int}/override")]
    [ProducesResponseType(typeof(ApiHttpMessageResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpMessageResponse>> ResetFundCategoryOverride(
        int fundId,
        int categoryId,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new ResetFundCategoryOverrideCommand(fundId, categoryId), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Reset fund category override failed | FundId={FundId} | CategoryId={CategoryId} | Reason={Reason} | TraceId={TraceId}", fundId, categoryId, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpMessageResponse("Fund category override reset successfully", traceId));
    }

    /// <summary>
    /// Returns all manual category overrides configured for a fund.
    /// </summary>
    /// <param name="fundId">Fund identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated list of category overrides.</returns>
    /// <response code="200">Category overrides retrieved successfully.</response>
    [HttpGet("funds/{fundId:int}/category-overrides")]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<FundCategoryOverride>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<FundCategoryOverride>>>> GetFundCategoryOverrides(
        int fundId,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetFundCategoryOverridesQuery(fundId), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Get fund category overrides failed | FundId={FundId} | Reason={Reason} | TraceId={TraceId}", fundId, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        var items = result.Data ?? new List<FundCategoryOverride>();
        return Ok(new ApiHttpResponse<PaginationDto<FundCategoryOverride>>(
            Message: items.Count == 0 ? "No overrides found" : "Category overrides retrieved successfully",
            TraceId: traceId,
            Data: new PaginationDto<FundCategoryOverride>
            {
                TotalItems = items.Count,
                TotalPages = items.Count == 0 ? 0 : 1,
                Items = items
            }));
    }

    /// <summary>
    /// Returns paginated funds belonging to a specific category.
    /// </summary>
    /// <param name="id">Category identifier.</param>
    /// <param name="search">Optional search term.</param>
    /// <param name="source">Optional source filter.</param>
    /// <param name="page">Page number (defaults to 1).</param>
    /// <param name="pageSize">Items per page (defaults to 50).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated funds in the category.</returns>
    /// <response code="200">Category funds retrieved successfully.</response>
    /// <response code="404">Category not found.</response>
    [HttpGet("categories/{id:int}/funds")]
    [ProducesResponseType(typeof(ApiHttpResponse<CategoryFundsResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<CategoryFundsResultDto>>> GetCategoryFunds(
        int id,
        [FromQuery] string? search,
        [FromQuery] string? source,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetCategoryFundsQuery(id, search, source, page, pageSize), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Get category funds failed | CategoryId={Id} | Reason={Reason} | TraceId={TraceId}", id, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<CategoryFundsResultDto>("Category funds retrieved successfully", traceId, result.Data));
    }

    /// <summary>
    /// Resets all manual classification and category overrides for a fund.
    /// </summary>
    /// <param name="fundId">Fund identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Reset summary result.</returns>
    /// <response code="200">Fund overrides reset successfully.</response>
    /// <response code="404">Fund not found.</response>
    [HttpDelete("funds/{fundId:int}/overrides")]
    [ProducesResponseType(typeof(ApiHttpResponse<ResetFundOverridesResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<ResetFundOverridesResultDto>>> ResetFundOverrides(
        int fundId,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new ResetFundOverridesCommand(fundId), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Reset fund overrides failed | FundId={FundId} | Reason={Reason} | TraceId={TraceId}", fundId, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<ResetFundOverridesResultDto>("Fund overrides reset successfully", traceId, result.Data));
    }

    /// <summary>
    /// Resets all manual fund overrides for a category.
    /// </summary>
    /// <param name="id">Category identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Reset summary result.</returns>
    /// <response code="200">Category overrides reset successfully.</response>
    /// <response code="404">Category not found.</response>
    [HttpDelete("categories/{id:int}/overrides")]
    [ProducesResponseType(typeof(ApiHttpResponse<ResetCategoryOverridesResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<ResetCategoryOverridesResultDto>>> ResetCategoryOverrides(
        int id,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new ResetCategoryOverridesCommand(id), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Reset category overrides failed | CategoryId={Id} | Reason={Reason} | TraceId={TraceId}", id, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<ResetCategoryOverridesResultDto>("Category overrides reset successfully", traceId, result.Data));
    }

    /// <summary>
    /// Returns paginated audit history of fund category changes.
    /// </summary>
    /// <param name="fundId">Optional fund ID filter.</param>
    /// <param name="categoryId">Optional category ID filter.</param>
    /// <param name="action">Optional change action filter.</param>
    /// <param name="fromDate">Optional start date filter.</param>
    /// <param name="toDate">Optional end date filter.</param>
    /// <param name="page">Page number (defaults to 1).</param>
    /// <param name="pageSize">Items per page (defaults to 50).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated category change history.</returns>
    /// <response code="200">Category changes retrieved successfully.</response>
    [HttpGet("category-changes")]
    [ProducesResponseType(typeof(ApiHttpResponse<CategoryChangesResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<CategoryChangesResultDto>>> GetCategoryChanges(
        [FromQuery] int? fundId,
        [FromQuery] int? categoryId,
        [FromQuery] CategoryChangeAction? action,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetCategoryChangesQuery(fundId, categoryId, action, fromDate, toDate, page, pageSize), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Get category changes failed | Reason={Reason} | TraceId={TraceId}", result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<CategoryChangesResultDto>("Category changes retrieved successfully", traceId, result.Data));
    }

    /// <summary>
    /// Returns paginated funds for administration.
    /// </summary>
    /// <param name="search">Optional search term.</param>
    /// <param name="type">Optional fund type filter.</param>
    /// <param name="page">Page number (defaults to 1).</param>
    /// <param name="pageSize">Items per page (defaults to 50).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated admin fund list.</returns>
    /// <response code="200">Admin funds retrieved successfully.</response>
    [HttpGet("funds")]
    [ProducesResponseType(typeof(ApiHttpResponse<AdminFundsResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<AdminFundsResultDto>>> GetAllFunds(
        [FromQuery] string? search,
        [FromQuery] string? type,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetAdminFundsQuery(search, type, page, pageSize), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Get admin funds failed | Reason={Reason} | TraceId={TraceId}", result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<AdminFundsResultDto>("Admin funds retrieved successfully", traceId, result.Data));
    }

    /// <summary>
    /// Returns a single fund entity for administration by ID.
    /// </summary>
    /// <param name="id">Fund identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Fund details.</returns>
    /// <response code="200">Fund retrieved successfully.</response>
    /// <response code="404">Fund not found.</response>
    [HttpGet("funds/{id:int}")]
    [ProducesResponseType(typeof(ApiHttpResponse<Fund>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<Fund>>> GetFund(
        int id,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetAdminFundByIdQuery(id), cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Get admin fund failed | Id={Id} | Reason={Reason} | TraceId={TraceId}", id, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        if (result.Data == null)
        {
            _logger.LogWarning("Admin fund not found | Id={Id} | TraceId={TraceId}", id, traceId);
            return NotFound(new ApiErrorResponse("Fund not found.", traceId));
        }

        return Ok(new ApiHttpResponse<Fund>("Fund retrieved successfully", traceId, result.Data));
    }

    /// <summary>
    /// Updates editable display metadata for a fund.
    /// </summary>
    /// <param name="id">Fund identifier.</param>
    /// <param name="request">Updated fund display fields.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Updated fund details.</returns>
    /// <response code="200">Fund details updated successfully.</response>
    /// <response code="400">Invalid fund details payload.</response>
    /// <response code="404">Fund not found.</response>
    [HttpPatch("funds/{id:int}")]
    [ProducesResponseType(typeof(ApiHttpResponse<Fund>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<Fund>>> UpdateFundDetails(
        int id,
        [FromBody] UpdateAdminFundDetailsRequest request,
        CancellationToken cancellationToken = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var cmd = new UpdateAdminFundDetailsCommand
        {
            Id = id,
            NameAr = request.NameAr,
            DisplayName = request.DisplayName,
            DescriptionAr = request.DescriptionAr
        };
        var result = await _mediator.Send(cmd, cancellationToken);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Update admin fund details failed | Id={Id} | Reason={Reason} | TraceId={TraceId}", id, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<Fund>("Fund details updated successfully", traceId, result.Data));
    }
}
