using MediatR;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Features.Funds.Categories.Dtos;
using Meezan.Application.Features.Funds.Categories.Queries.GetFundCategories;
using Meezan.Application.Features.Funds.Classification.Dtos;
using Meezan.Application.Features.Funds.Classification.Queries.GetFundClassificationTree;
using Meezan.Application.Features.Funds.Details.Dtos;
using Meezan.Application.Features.Funds.Details.Queries.GetFundById;
using Meezan.Application.Features.Funds.Details.Queries.GetFundBySlug;
using Meezan.Application.Features.Funds.Listing.Dtos;
using Meezan.Application.Features.Funds.Listing.Queries.GetFundAssetManagers;
using Meezan.Application.Features.Funds.Listing.Queries.GetFunds;
using Meezan.Application.Features.Funds.Listing.Queries.GetFundStats;
using Meezan.Application.Features.Funds.Types.Dtos;
using Meezan.Application.Features.Funds.Types.Queries.GetFundTypes;
using Meezan.WebApi.Common;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Meezan.WebApi.Controllers.Public;

/// <summary>
/// Provides public Egyptian mutual funds listing, filtering, classification trees, KPIs, and fund details.
/// </summary>
[ApiController]
[Route("api/funds")]
public class FundsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<FundsController> _logger;

    public FundsController(
        IMediator mediator,
        ILogger<FundsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Searches, filters, sorts, and paginates funds with effective classification and type metadata.
    /// </summary>
    /// <param name="search">Optional search term for fund name or code.</param>
    /// <param name="type">Optional fund type slug filter.</param>
    /// <param name="subType">Optional fund sub-type slug filter.</param>
    /// <param name="leaf">Optional leaf classification slug filter.</param>
    /// <param name="node">Optional classification tree node slug filter.</param>
    /// <param name="riskLevel">Optional risk level filter.</param>
    /// <param name="assetManagerId">Optional asset manager ID filter.</param>
    /// <param name="isIslamic">Optional Shariah-compliance filter.</param>
    /// <param name="isFeatured">Optional featured fund filter.</param>
    /// <param name="categoryId">Optional category ID filter.</param>
    /// <param name="minManagementFee">Optional minimum management fee filter.</param>
    /// <param name="maxManagementFee">Optional maximum management fee filter.</param>
    /// <param name="minInvestment">Optional minimum investment amount filter.</param>
    /// <param name="maxInvestment">Optional maximum investment amount filter.</param>
    /// <param name="sortBy">Optional field name to sort by.</param>
    /// <param name="sortDir">Sort direction (asc or desc, defaults to desc).</param>
    /// <param name="page">Page number (defaults to 1).</param>
    /// <param name="pageSize">Number of items per page (defaults to 20).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated list of funds matching the provided filters.</returns>
    /// <response code="200">Funds retrieved successfully.</response>
    /// <response code="400">Failed to retrieve funds.</response>
    [HttpGet]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead60Policy)]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<FundListItemDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<FundListItemDto>>>> GetFunds(
        [FromQuery] string? search,
        [FromQuery] string? type,
        [FromQuery] string? subType,
        [FromQuery] string? leaf,
        [FromQuery] string? node,
        [FromQuery] string? riskLevel,
        [FromQuery] long? assetManagerId,
        [FromQuery] bool? isIslamic,
        [FromQuery] bool? isFeatured,
        [FromQuery] int? categoryId,
        [FromQuery] decimal? minManagementFee,
        [FromQuery] decimal? maxManagementFee,
        [FromQuery] decimal? minInvestment,
        [FromQuery] decimal? maxInvestment,
        [FromQuery] string? sortBy,
        [FromQuery] string sortDir = "desc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new GetFundsQuery
        {
            Search = search,
            Type = type,
            SubType = subType,
            Leaf = leaf,
            Node = node,
            RiskLevel = riskLevel,
            AssetManagerId = assetManagerId,
            IsIslamic = isIslamic,
            IsFeatured = isFeatured,
            CategoryId = categoryId,
            MinManagementFee = minManagementFee,
            MaxManagementFee = maxManagementFee,
            MinInvestment = minInvestment,
            MaxInvestment = maxInvestment,
            SortBy = sortBy,
            SortDir = sortDir,
            Page = page,
            PageSize = pageSize
        };

        var result = await _mediator.Send(query, cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get funds failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        var data = new PaginationDto<FundListItemDto>
        {
            TotalItems = result.Data?.TotalCount ?? 0,
            TotalPages = result.Data?.TotalPages ?? 0,
            Items = result.Data?.Items ?? new List<FundListItemDto>()
        };

        if (data.Items.Count == 0)
        {
            _logger.LogWarning(
                "Get funds returned empty | TraceId={TraceId}",
                HttpContext.TraceIdentifier);

            return Ok(new ApiHttpResponse<PaginationDto<FundListItemDto>>(
                Message: "No funds found",
                TraceId: HttpContext.TraceIdentifier,
                Data: data));
        }

        return Ok(new ApiHttpResponse<PaginationDto<FundListItemDto>>(
            Message: "Funds retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: data));
    }

    /// <summary>
    /// Returns the editable fund type catalog powering the public dropdown.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated list of fund type options.</returns>
    /// <response code="200">Fund types retrieved successfully.</response>
    /// <response code="400">Failed to retrieve fund types.</response>
    [HttpGet("types")]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead300Policy)]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<FundTypeOptionDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<FundTypeOptionDto>>>> GetTypes(
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetFundTypesQuery(), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get fund types failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        var items = result.Data ?? new List<FundTypeOptionDto>();
        var data = new PaginationDto<FundTypeOptionDto>
        {
            TotalItems = items.Count,
            TotalPages = items.Count == 0 ? 0 : 1,
            Items = items
        };

        if (items.Count == 0)
        {
            _logger.LogWarning(
                "Get fund types returned empty | TraceId={TraceId}",
                HttpContext.TraceIdentifier);

            return Ok(new ApiHttpResponse<PaginationDto<FundTypeOptionDto>>(
                Message: "No fund types found",
                TraceId: HttpContext.TraceIdentifier,
                Data: data));
        }

        return Ok(new ApiHttpResponse<PaginationDto<FundTypeOptionDto>>(
            Message: "Fund types retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: data));
    }

    /// <summary>
    /// Returns distinct asset managers with fund counts for public filtering.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated list of asset manager options.</returns>
    /// <response code="200">Asset managers retrieved successfully.</response>
    /// <response code="400">Failed to retrieve asset managers.</response>
    [HttpGet("managers")]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead300Policy)]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<FundAssetManagerOptionDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<FundAssetManagerOptionDto>>>> GetManagers(
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetFundAssetManagersQuery(), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get fund asset managers failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        var items = result.Data ?? new List<FundAssetManagerOptionDto>();
        var data = new PaginationDto<FundAssetManagerOptionDto>
        {
            TotalItems = items.Count,
            TotalPages = items.Count == 0 ? 0 : 1,
            Items = items
        };

        if (items.Count == 0)
        {
            _logger.LogWarning(
                "Get fund asset managers returned empty | TraceId={TraceId}",
                HttpContext.TraceIdentifier);

            return Ok(new ApiHttpResponse<PaginationDto<FundAssetManagerOptionDto>>(
                Message: "No asset managers found",
                TraceId: HttpContext.TraceIdentifier,
                Data: data));
        }

        return Ok(new ApiHttpResponse<PaginationDto<FundAssetManagerOptionDto>>(
            Message: "Asset managers retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: data));
    }

    /// <summary>
    /// Returns the hierarchical fund classification tree with direct and total fund counts.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated list of classification tree root nodes.</returns>
    /// <response code="200">Classification tree retrieved successfully.</response>
    /// <response code="400">Failed to retrieve classification tree.</response>
    [HttpGet("classification-tree")]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead300Policy)]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<FundClassificationTreeDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<FundClassificationTreeDto>>>> GetClassificationTree(
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetFundClassificationTreeQuery(), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get fund classification tree failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        var items = result.Data ?? new List<FundClassificationTreeDto>();
        var data = new PaginationDto<FundClassificationTreeDto>
        {
            TotalItems = items.Count,
            TotalPages = items.Count == 0 ? 0 : 1,
            Items = items
        };

        if (items.Count == 0)
        {
            _logger.LogWarning(
                "Get fund classification tree returned empty | TraceId={TraceId}",
                HttpContext.TraceIdentifier);

            return Ok(new ApiHttpResponse<PaginationDto<FundClassificationTreeDto>>(
                Message: "No classification nodes found",
                TraceId: HttpContext.TraceIdentifier,
                Data: data));
        }

        return Ok(new ApiHttpResponse<PaginationDto<FundClassificationTreeDto>>(
            Message: "Classification tree retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: data));
    }

    /// <summary>
    /// Returns lightweight KPI aggregates for the public funds page header strip.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Aggregated fund KPI statistics.</returns>
    /// <response code="200">Fund statistics retrieved successfully.</response>
    /// <response code="400">Failed to retrieve fund statistics.</response>
    [HttpGet("stats")]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead60Policy)]
    [ProducesResponseType(typeof(ApiHttpResponse<FundStatsDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<FundStatsDto>>> GetFundStats(
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetFundStatsQuery(), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get fund stats failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        return Ok(new ApiHttpResponse<FundStatsDto>(
            Message: "Fund statistics retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }

    /// <summary>
    /// Returns the public list of visible fund categories.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated list of visible fund categories.</returns>
    /// <response code="200">Fund categories retrieved successfully.</response>
    /// <response code="400">Failed to retrieve fund categories.</response>
    [HttpGet("categories")]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<FundCategoryDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<FundCategoryDto>>>> GetCategories(
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetFundCategoriesQuery(), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get fund categories failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        var items = result.Data ?? new List<FundCategoryDto>();
        var data = new PaginationDto<FundCategoryDto>
        {
            TotalItems = items.Count,
            TotalPages = items.Count == 0 ? 0 : 1,
            Items = items
        };

        if (items.Count == 0)
        {
            _logger.LogWarning(
                "Get fund categories returned empty | TraceId={TraceId}",
                HttpContext.TraceIdentifier);

            return Ok(new ApiHttpResponse<PaginationDto<FundCategoryDto>>(
                Message: "No fund categories found",
                TraceId: HttpContext.TraceIdentifier,
                Data: data));
        }

        return Ok(new ApiHttpResponse<PaginationDto<FundCategoryDto>>(
            Message: "Fund categories retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: data));
    }

    /// <summary>
    /// Returns detailed information for a single fund by its integer identifier.
    /// </summary>
    /// <param name="id">Fund integer identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Fund details if found.</returns>
    /// <response code="200">Fund retrieved successfully.</response>
    /// <response code="400">Failed to retrieve fund.</response>
    /// <response code="404">Fund not found.</response>
    [HttpGet("{id:int}")]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead60Policy)]
    [ProducesResponseType(typeof(ApiHttpResponse<FundDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<FundDetailDto>>> GetFund(
        int id,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetFundByIdQuery(id), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get fund by id failed | FundId={FundId} | Reason={Reason} | TraceId={TraceId}",
                id,
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        return Ok(new ApiHttpResponse<FundDetailDto>(
            Message: "Fund retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }

    /// <summary>
    /// Returns detailed information for a single fund by its unique slug.
    /// </summary>
    /// <param name="slug">Unique fund slug.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Fund details if found.</returns>
    /// <response code="200">Fund retrieved successfully.</response>
    /// <response code="400">Failed to retrieve fund.</response>
    /// <response code="404">Fund not found.</response>
    [HttpGet("slug/{slug}")]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead60Policy)]
    [ProducesResponseType(typeof(ApiHttpResponse<FundDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<FundDetailDto>>> GetFundBySlug(
        string slug,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetFundBySlugQuery(slug), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get fund by slug failed | Slug={Slug} | Reason={Reason} | TraceId={TraceId}",
                slug,
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        return Ok(new ApiHttpResponse<FundDetailDto>(
            Message: "Fund retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }
}
