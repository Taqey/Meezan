using MediatR;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Features.Indices.Commands.UploadIndexFile;
using Meezan.Application.Features.Indices.DTOs;
using Meezan.Application.Features.Indices.Queries.GetIndexConstituents;
using Meezan.Application.Features.Indices.Queries.GetIndices;
using Meezan.WebApi.Common;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Meezan.WebApi.Controllers.Public;

/// <summary>
/// Provides public EGX market indices, paginated index constituents, and admin constituent file uploads.
/// </summary>
[ApiController]
[Route("api/indices")]
public class IndicesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<IndicesController> _logger;

    public IndicesController(
        IMediator mediator,
        ILogger<IndicesController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Returns all indices with summary metadata and constituent counts.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated list of market indices.</returns>
    /// <response code="200">Indices retrieved successfully.</response>
    /// <response code="400">Failed to retrieve indices.</response>
    [HttpGet]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead60Policy)]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<IndexSummaryDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<IndexSummaryDto>>>> GetAll(
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetIndicesQuery(), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get indices failed | Reason={Reason} | TraceId={TraceId}",
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        var items = result.Data ?? new List<IndexSummaryDto>();
        var data = new PaginationDto<IndexSummaryDto>
        {
            TotalItems = items.Count,
            TotalPages = items.Count == 0 ? 0 : 1,
            Items = items
        };

        if (items.Count == 0)
        {
            _logger.LogWarning(
                "Get indices returned empty | TraceId={TraceId}",
                HttpContext.TraceIdentifier);

            return Ok(new ApiHttpResponse<PaginationDto<IndexSummaryDto>>(
                Message: "No indices found",
                TraceId: HttpContext.TraceIdentifier,
                Data: data));
        }

        return Ok(new ApiHttpResponse<PaginationDto<IndexSummaryDto>>(
            Message: "Indices retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: data));
    }

    /// <summary>
    /// Returns paginated constituents for a specific index with market data, fair value, and weights.
    /// </summary>
    /// <param name="indexCode">Target index code (e.g., EGX30).</param>
    /// <param name="page">Optional page number.</param>
    /// <param name="pageSize">Optional page size.</param>
    /// <param name="sortBy">Optional field name to sort by.</param>
    /// <param name="sortDir">Optional sort direction (asc or desc).</param>
    /// <param name="search">Optional search term for ticker or name.</param>
    /// <param name="shariahStatus">Optional single Shariah status filter.</param>
    /// <param name="shariahStatuses">Optional multiple Shariah status filters.</param>
    /// <param name="priceComparison">Optional fair value price comparison filter.</param>
    /// <param name="minCompliantSources">Optional minimum compliant Shariah sources filter.</param>
    /// <param name="minPeRatio">Optional minimum P/E ratio filter.</param>
    /// <param name="maxPeRatio">Optional maximum P/E ratio filter.</param>
    /// <param name="minPbRatio">Optional minimum P/B ratio filter.</param>
    /// <param name="maxPbRatio">Optional maximum P/B ratio filter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated constituents for the requested index.</returns>
    /// <response code="200">Index constituents retrieved successfully.</response>
    /// <response code="400">Invalid request or failed to retrieve constituents.</response>
    /// <response code="404">Index not found.</response>
    [HttpGet("{indexCode}/constituents")]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead60Policy)]
    [ProducesResponseType(typeof(ApiHttpResponse<IndexConstituentsPagedResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<IndexConstituentsPagedResultDto>>> GetConstituents(
        [FromRoute] string indexCode,
        [FromQuery] int? page,
        [FromQuery] int? pageSize,
        [FromQuery] string? sortBy,
        [FromQuery] string? sortDir,
        [FromQuery] string? search,
        [FromQuery] string? shariahStatus,
        [FromQuery] string[]? shariahStatuses,
        [FromQuery] string? priceComparison,
        [FromQuery] int? minCompliantSources,
        [FromQuery] decimal? minPeRatio,
        [FromQuery] decimal? maxPeRatio,
        [FromQuery] decimal? minPbRatio,
        [FromQuery] decimal? maxPbRatio,
        CancellationToken cancellationToken)
    {
        var query = new GetIndexConstituentsQuery(
            indexCode, page, pageSize, sortBy, sortDir, search, shariahStatus, shariahStatuses, priceComparison,
            minCompliantSources, minPeRatio, maxPeRatio, minPbRatio, maxPbRatio);
        var result = await _mediator.Send(query, cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Get index constituents failed | IndexCode={IndexCode} | Reason={Reason} | TraceId={TraceId}",
                indexCode,
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        return Ok(new ApiHttpResponse<IndexConstituentsPagedResultDto>(
            Message: "Index constituents retrieved successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }

    /// <summary>
    /// Uploads an Excel file to update index constituents and stocks.
    /// </summary>
    /// <param name="indexCode">Target index code (e.g., EGX30).</param>
    /// <param name="file">Excel file containing index constituents.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Summary of uploaded and updated constituents.</returns>
    /// <response code="200">Index file processed successfully.</response>
    /// <response code="400">Uploaded file is empty or invalid.</response>
    /// <response code="404">Index not found.</response>
    /// <response code="500">Unexpected error while processing the file.</response>
    [HttpPost("{indexCode}/upload")]
    [Authorize(Policy = "AdminOnly")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ApiHttpResponse<UploadIndexFileResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiHttpResponse<UploadIndexFileResultDto>>> UploadIndexFile(
        [FromRoute] string indexCode,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            _logger.LogWarning(
                "Upload index file failed: empty file | IndexCode={IndexCode} | TraceId={TraceId}",
                indexCode,
                HttpContext.TraceIdentifier);

            return BadRequest(new ApiErrorResponse("File must not be empty.", HttpContext.TraceIdentifier));
        }

        using var stream = file.OpenReadStream();
        var command = new UploadIndexFileCommand(
            IndexCode: indexCode,
            FileStream: stream,
            FileName: file.FileName,
            UploadedBy: User?.Identity?.Name ?? "Anonymous");

        var result = await _mediator.Send(command, cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Upload index file failed | IndexCode={IndexCode} | FileName={FileName} | Reason={Reason} | TraceId={TraceId}",
                indexCode,
                file.FileName,
                result.Message,
                HttpContext.TraceIdentifier);

            return result.ToErrorActionResult(HttpContext.TraceIdentifier);
        }

        return Ok(new ApiHttpResponse<UploadIndexFileResultDto>(
            Message: "Index file uploaded successfully",
            TraceId: HttpContext.TraceIdentifier,
            Data: result.Data));
    }
}
