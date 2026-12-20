using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Features.Stocks.Commands.AddStockToIndex;
using Meezan.Application.Features.Stocks.Commands.AssignSector;
using Meezan.Application.Features.Stocks.Commands.CreateStock;
using Meezan.Application.Features.Stocks.Commands.ImportGrowthAndPeg;
using Meezan.Application.Features.Stocks.Commands.RemoveFromSector;
using Meezan.Application.Features.Stocks.Commands.RemoveStockFromIndex;
using Meezan.Application.Features.Stocks.Commands.SyncGrowthAndPeg;
using Meezan.Application.Features.Stocks.Commands.UpdateStockMetadata;
using Meezan.Application.Features.Stocks.DTOs;
using Meezan.Application.Features.Stocks.Queries.GetIndexPickers;
using Meezan.Application.Features.Stocks.Queries.GetSectorPickers;
using Meezan.Application.Features.Stocks.Queries.SearchStocks;
using Meezan.WebApi.Common;
using Meezan.WebApi.Contracts.AdminStocksManagement;
using Meezan.WebApi.Contracts.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Admin;

/// <summary>
/// Admin endpoints for managing stocks, sector assignments, index memberships, metadata, and growth/PEG imports.
/// </summary>
[ApiController]
[Route("api/admin/stocks-management")]
[Authorize(Roles = "Admin")]
public class AdminStocksManagementController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AdminStocksManagementController> _logger;

    public AdminStocksManagementController(
        IMediator mediator,
        ILogger<AdminStocksManagementController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Searches stocks by ticker or name (including inactive stocks).
    /// </summary>
    /// <param name="q">Optional search term.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated list of matching stocks.</returns>
    /// <response code="200">Stocks retrieved successfully.</response>
    /// <response code="400">Failed to search stocks.</response>
    [HttpGet("search")]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<StockManagementItemDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<StockManagementItemDto>>>> Search(
        [FromQuery] string? q,
        CancellationToken cancellationToken)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new SearchStocksQuery(q), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Search stocks failed | Query={Query} | Reason={Reason} | TraceId={TraceId}", q, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        var items = result.Data ?? new List<StockManagementItemDto>();
        return Ok(new ApiHttpResponse<PaginationDto<StockManagementItemDto>>(
            Message: items.Count == 0 ? "No stocks found" : "Stocks retrieved successfully",
            TraceId: traceId,
            Data: new PaginationDto<StockManagementItemDto>
            {
                TotalItems = items.Count,
                TotalPages = items.Count == 0 ? 0 : 1,
                Items = items
            }));
    }

    /// <summary>
    /// Creates a new stock record.
    /// </summary>
    /// <param name="request">Stock creation payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created stock record.</returns>
    /// <response code="201">Stock created successfully.</response>
    /// <response code="400">Invalid stock payload.</response>
    /// <response code="409">A stock with the same ticker already exists.</response>
    [HttpPost]
    [ProducesResponseType(typeof(ApiHttpResponse<StockManagementItemDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiHttpResponse<StockManagementItemDto>>> CreateStock(
        [FromBody] CreateStockRequest request,
        CancellationToken cancellationToken)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var cmd = new CreateStockCommand(request.Ticker, request.NameAr, request.NameEn, request.SectorId);
        var result = await _mediator.Send(cmd, cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Create stock failed | Ticker={Ticker} | Reason={Reason} | TraceId={TraceId}", request.Ticker, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return CreatedAtAction(
            nameof(Search),
            new { q = result.Data!.Ticker },
            new ApiHttpResponse<StockManagementItemDto>(
                Message: "Stock created successfully",
                TraceId: traceId,
                Data: result.Data));
    }

    /// <summary>
    /// Assigns or moves a stock to a sector (sets IsManual = true).
    /// </summary>
    /// <param name="stockId">Stock integer identifier.</param>
    /// <param name="request">Target sector payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Updated stock management item.</returns>
    /// <response code="200">Sector assigned successfully.</response>
    /// <response code="400">Invalid sector assignment request.</response>
    /// <response code="404">Stock or sector not found.</response>
    [HttpPatch("{stockId:int}/sector")]
    [ProducesResponseType(typeof(ApiHttpResponse<StockManagementItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<StockManagementItemDto>>> AssignSector(
        [FromRoute] int stockId,
        [FromBody] AssignSectorRequest request,
        CancellationToken cancellationToken)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new AssignSectorCommand(stockId, request.SectorId), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Assign sector failed | StockId={StockId} | SectorId={SectorId} | Reason={Reason} | TraceId={TraceId}", stockId, request.SectorId, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<StockManagementItemDto>(
            Message: "Stock sector assigned successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Removes a stock from its current sector and clears IsManual.
    /// </summary>
    /// <param name="stockId">Stock integer identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Updated stock management item.</returns>
    /// <response code="200">Stock removed from sector successfully.</response>
    /// <response code="404">Stock not found.</response>
    [HttpDelete("{stockId:int}/sector")]
    [ProducesResponseType(typeof(ApiHttpResponse<StockManagementItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<StockManagementItemDto>>> RemoveFromSector(
        [FromRoute] int stockId,
        CancellationToken cancellationToken)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new RemoveFromSectorCommand(stockId), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Remove stock from sector failed | StockId={StockId} | Reason={Reason} | TraceId={TraceId}", stockId, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<StockManagementItemDto>(
            Message: "Stock removed from sector successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Returns all sectors (including empty ones) for admin pickers.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated list of sector picker options.</returns>
    /// <response code="200">Sector pickers retrieved successfully.</response>
    [HttpGet("sectors")]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<SectorPickerItemDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<SectorPickerItemDto>>>> GetAllSectors(
        CancellationToken cancellationToken)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetSectorPickersQuery(), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Get sector pickers failed | Reason={Reason} | TraceId={TraceId}", result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        var items = result.Data ?? new List<SectorPickerItemDto>();
        return Ok(new ApiHttpResponse<PaginationDto<SectorPickerItemDto>>(
            Message: items.Count == 0 ? "No sectors found" : "Sectors retrieved successfully",
            TraceId: traceId,
            Data: new PaginationDto<SectorPickerItemDto>
            {
                TotalItems = items.Count,
                TotalPages = items.Count == 0 ? 0 : 1,
                Items = items
            }));
    }

    /// <summary>
    /// Returns all indices for admin pickers.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated list of index picker options.</returns>
    /// <response code="200">Index pickers retrieved successfully.</response>
    [HttpGet("indices")]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<IndexPickerItemDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<IndexPickerItemDto>>>> GetAllIndices(
        CancellationToken cancellationToken)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetIndexPickersQuery(), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Get index pickers failed | Reason={Reason} | TraceId={TraceId}", result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        var items = result.Data ?? new List<IndexPickerItemDto>();
        return Ok(new ApiHttpResponse<PaginationDto<IndexPickerItemDto>>(
            Message: items.Count == 0 ? "No indices found" : "Indices retrieved successfully",
            TraceId: traceId,
            Data: new PaginationDto<IndexPickerItemDto>
            {
                TotalItems = items.Count,
                TotalPages = items.Count == 0 ? 0 : 1,
                Items = items
            }));
    }

    /// <summary>
    /// Adds a stock to an index's constituents.
    /// </summary>
    /// <param name="stockId">Stock integer identifier.</param>
    /// <param name="indexId">Index integer identifier.</param>
    /// <param name="request">Optional weight and effective date payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Constituent management item.</returns>
    /// <response code="200">Stock added to index successfully.</response>
    /// <response code="404">Stock or index not found.</response>
    [HttpPost("{stockId:int}/indices/{indexId:int}")]
    [ProducesResponseType(typeof(ApiHttpResponse<ConstituentManagementItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<ConstituentManagementItemDto>>> AddToIndex(
        [FromRoute] int stockId,
        [FromRoute] int indexId,
        [FromBody] AddToIndexRequest? request,
        CancellationToken cancellationToken)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(
            new AddStockToIndexCommand(stockId, indexId, request?.Weight, request?.EffectiveDate),
            cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Add stock to index failed | StockId={StockId} | IndexId={IndexId} | Reason={Reason} | TraceId={TraceId}", stockId, indexId, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<ConstituentManagementItemDto>(
            Message: "Stock added to index successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Removes a stock from an index's constituents.
    /// </summary>
    /// <param name="stockId">Stock integer identifier.</param>
    /// <param name="indexId">Index integer identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Confirmation message.</returns>
    /// <response code="200">Stock removed from index successfully.</response>
    /// <response code="404">Constituent record not found.</response>
    [HttpDelete("{stockId:int}/indices/{indexId:int}")]
    [ProducesResponseType(typeof(ApiHttpMessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpMessageResponse>> RemoveFromIndex(
        [FromRoute] int stockId,
        [FromRoute] int indexId,
        CancellationToken cancellationToken)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new RemoveStockFromIndexCommand(stockId, indexId), cancellationToken);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Remove stock from index failed | StockId={StockId} | IndexId={IndexId} | Reason={Reason} | TraceId={TraceId}", stockId, indexId, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpMessageResponse(
            Message: "Stock removed from index successfully",
            TraceId: traceId));
    }

    /// <summary>
    /// Updates stock metadata fields (ticker, names, active flag, sector).
    /// </summary>
    /// <param name="stockId">Stock integer identifier.</param>
    /// <param name="req">Updated stock metadata payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Updated stock metadata result.</returns>
    /// <response code="200">Stock metadata updated successfully.</response>
    /// <response code="400">Invalid metadata payload.</response>
    /// <response code="404">Stock not found.</response>
    [HttpPatch("{stockId:int}")]
    [ProducesResponseType(typeof(ApiHttpResponse<UpdatedStockMetadataResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<UpdatedStockMetadataResult>>> UpdateStockMetadata(
        [FromRoute] int stockId,
        [FromBody] UpdateStockMetadataRequest req,
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(
            new UpdateStockMetadataCommand(
                stockId,
                new UpdateStockMetadataDto(req.Ticker, req.NameAr, req.NameEn, req.IsActive, req.SectorId)),
            ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Update stock metadata failed | StockId={StockId} | Reason={Reason} | TraceId={TraceId}", stockId, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<UpdatedStockMetadataResult>(
            Message: "Stock metadata updated successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Bulk-imports earnings growth, EPS growth, and PEG ratio metrics for stocks.
    /// </summary>
    /// <param name="rows">List of growth and PEG import rows.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Import summary result.</returns>
    /// <response code="200">Growth and PEG rows imported successfully.</response>
    /// <response code="400">Invalid import payload.</response>
    [HttpPost("growth-peg/import")]
    [ProducesResponseType(typeof(ApiHttpResponse<GrowthPegImportResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<GrowthPegImportResultDto>>> ImportGrowthAndPeg(
        [FromBody] List<GrowthPegImportRow> rows,
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var mapped = (rows ?? new List<GrowthPegImportRow>())
            .Select(r => new GrowthPegImportRowDto(r.Ticker, r.EarningsGrowthRate, r.EpsGrowthRate, r.PegRatio))
            .ToList();
        var result = await _mediator.Send(new ImportGrowthAndPegCommand(mapped), ct);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Import growth/PEG failed | RowCount={Count} | Reason={Reason} | TraceId={TraceId}", mapped.Count, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<GrowthPegImportResultDto>(
            Message: "Growth and PEG data imported successfully",
            TraceId: traceId,
            Data: result.Data));
    }

    /// <summary>
    /// Synchronizes earnings growth, EPS growth, and PEG ratios from Simply Wall St.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Sync summary result.</returns>
    /// <response code="200">Growth and PEG sync completed successfully.</response>
    [HttpPost("growth-peg/sync")]
    [ProducesResponseType(typeof(ApiHttpResponse<GrowthPegSyncResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<GrowthPegSyncResultDto>>> SyncGrowthAndPegFromSimplyWallSt(
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        _logger.LogInformation("Admin triggered growth/PEG sync | TraceId={TraceId}", traceId);
        var data = await _mediator.Send(new SyncGrowthAndPegCommand(), ct);

        return Ok(new ApiHttpResponse<GrowthPegSyncResultDto>(
            Message: "Growth and PEG sync completed successfully",
            TraceId: traceId,
            Data: data));
    }
}
