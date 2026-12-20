using MediatR;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Features.Funds.Types.Commands.BulkAddFundsToType;
using Meezan.Application.Features.Funds.Types.Commands.ClearFundType;
using Meezan.Application.Features.Funds.Types.Commands.CreateFundType;
using Meezan.Application.Features.Funds.Types.Commands.DeleteFundType;
using Meezan.Application.Features.Funds.Types.Commands.MergeFundTypes;
using Meezan.Application.Features.Funds.Types.Commands.MoveFundType;
using Meezan.Application.Features.Funds.Types.Commands.ReorderFundTypes;
using Meezan.Application.Features.Funds.Types.Commands.RestoreFundType;
using Meezan.Application.Features.Funds.Types.Commands.SetFundType;
using Meezan.Application.Features.Funds.Types.Commands.UpdateFundType;
using Meezan.Application.Features.Funds.Types.Queries.GetAdminFundTypes;
using Meezan.Application.Features.Funds.Types.Queries.GetFundTypeById;
using Meezan.Application.Features.Funds.Types.Queries.GetFundTypeChanges;
using Meezan.Application.Features.Funds.Types.Queries.GetTypeFunds;
using Meezan.Domain.Entities;
using Meezan.WebApi.Common;
using Meezan.WebApi.Contracts.AdminFundTypes;
using Meezan.WebApi.Contracts.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Admin;

/// <summary>
/// Provides admin CRUD, ordering, merging, and fund assignment endpoints for editable fund types.
/// </summary>
[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/admin/funds/types")]
public class AdminFundTypesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AdminFundTypesController> _logger;

    public AdminFundTypesController(
        IMediator mediator,
        ILogger<AdminFundTypesController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Returns all fund type definitions.
    /// </summary>
    /// <param name="includeDeleted">Whether to include soft-deleted fund types.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Paginated list of admin fund type items.</returns>
    /// <response code="200">Fund types retrieved successfully.</response>
    [HttpGet]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<AdminFundTypeItemDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<AdminFundTypeItemDto>>>> GetAll(
        [FromQuery] bool includeDeleted = false,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetAdminFundTypesQuery(includeDeleted), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Get admin fund types failed | Reason={Reason} | TraceId={TraceId}", result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        var items = result.Data ?? new List<AdminFundTypeItemDto>();
        return Ok(new ApiHttpResponse<PaginationDto<AdminFundTypeItemDto>>(
            Message: items.Count == 0 ? "No fund types found" : "Fund types retrieved successfully",
            TraceId: traceId,
            Data: new PaginationDto<AdminFundTypeItemDto>
            {
                TotalItems = items.Count,
                TotalPages = items.Count == 0 ? 0 : 1,
                Items = items
            }));
    }

    /// <summary>
    /// Returns a single fund type definition by ID.
    /// </summary>
    /// <param name="id">Fund type identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Fund type definition details.</returns>
    /// <response code="200">Fund type retrieved successfully.</response>
    /// <response code="404">Fund type not found.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiHttpResponse<FundTypeDefinition>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<FundTypeDefinition>>> GetById(int id, CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetFundTypeByIdQuery(id), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Get fund type failed | Id={Id} | Reason={Reason} | TraceId={TraceId}", id, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        if (result.Data == null)
        {
            _logger.LogWarning("Fund type not found | Id={Id} | TraceId={TraceId}", id, traceId);
            return NotFound(new ApiErrorResponse("Fund type not found.", traceId));
        }

        return Ok(new ApiHttpResponse<FundTypeDefinition>("Fund type retrieved successfully", traceId, result.Data));
    }

    /// <summary>
    /// Creates a new fund type definition.
    /// </summary>
    /// <param name="req">Fund type creation payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Created fund type definition.</returns>
    /// <response code="200">Fund type created successfully.</response>
    /// <response code="400">Invalid fund type payload.</response>
    [HttpPost]
    [ProducesResponseType(typeof(ApiHttpResponse<FundTypeDefinition>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiHttpResponse<FundTypeDefinition>>> Create(
        [FromBody] CreateFundTypeRequest req,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var cmd = new CreateFundTypeCommand
        {
            NameAr = req.NameAr,
            NameEn = req.NameEn,
            Slug = req.Slug,
            Icon = req.Icon,
            Color = req.Color,
            DisplayOrder = req.DisplayOrder,
            IsVisible = req.IsVisible
        };
        var result = await _mediator.Send(cmd, ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Create fund type failed | Slug={Slug} | Reason={Reason} | TraceId={TraceId}", req.Slug, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<FundTypeDefinition>("Fund type created successfully", traceId, result.Data));
    }

    /// <summary>
    /// Updates an existing fund type definition.
    /// </summary>
    /// <param name="id">Fund type identifier.</param>
    /// <param name="req">Updated fund type fields.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Updated fund type definition.</returns>
    /// <response code="200">Fund type updated successfully.</response>
    /// <response code="404">Fund type not found.</response>
    [HttpPatch("{id:int}")]
    [ProducesResponseType(typeof(ApiHttpResponse<FundTypeDefinition>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<FundTypeDefinition>>> Update(
        int id,
        [FromBody] UpdateFundTypeRequest req,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var cmd = new UpdateFundTypeCommand
        {
            Id = id,
            NameAr = req.NameAr,
            NameEn = req.NameEn,
            Icon = req.Icon,
            Color = req.Color,
            DisplayOrder = req.DisplayOrder,
            IsVisible = req.IsVisible
        };
        var result = await _mediator.Send(cmd, ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Update fund type failed | Id={Id} | Reason={Reason} | TraceId={TraceId}", id, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<FundTypeDefinition>("Fund type updated successfully", traceId, result.Data));
    }

    /// <summary>
    /// Deletes or previews deletion of a fund type definition.
    /// </summary>
    /// <param name="id">Fund type identifier.</param>
    /// <param name="confirm">Must be true to execute deletion.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Delete preview or execution summary.</returns>
    /// <response code="200">Fund type deletion processed successfully.</response>
    /// <response code="400">Invalid deletion request.</response>
    /// <response code="404">Fund type not found.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiHttpResponse<DeleteFundTypeResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<DeleteFundTypeResultDto>>> Delete(
        int id,
        [FromQuery] bool confirm = false,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new DeleteFundTypeCommand(id, confirm), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Delete fund type failed | Id={Id} | Reason={Reason} | TraceId={TraceId}", id, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<DeleteFundTypeResultDto>("Fund type deletion processed successfully", traceId, result.Data));
    }

    /// <summary>
    /// Restores a previously soft-deleted fund type definition.
    /// </summary>
    /// <param name="id">Fund type identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Restored fund type definition.</returns>
    /// <response code="200">Fund type restored successfully.</response>
    /// <response code="404">Fund type not found.</response>
    [HttpPost("{id:int}/restore")]
    [ProducesResponseType(typeof(ApiHttpResponse<FundTypeDefinition>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<FundTypeDefinition>>> Restore(int id, CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new RestoreFundTypeCommand(id), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Restore fund type failed | Id={Id} | Reason={Reason} | TraceId={TraceId}", id, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<FundTypeDefinition>("Fund type restored successfully", traceId, result.Data));
    }

    /// <summary>
    /// Merges one fund type into another target fund type.
    /// </summary>
    /// <param name="req">Source and target fund type IDs.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Merge operation summary.</returns>
    /// <response code="200">Fund types merged successfully.</response>
    /// <response code="404">Source or target fund type not found.</response>
    [HttpPost("merge")]
    [ProducesResponseType(typeof(ApiHttpResponse<MergeFundTypesResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<MergeFundTypesResultDto>>> Merge(
        [FromBody] MergeFundTypesRequest req,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new MergeFundTypesCommand(req.SourceId, req.TargetId), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Merge fund types failed | Source={SourceId} | Target={TargetId} | Reason={Reason} | TraceId={TraceId}", req.SourceId, req.TargetId, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<MergeFundTypesResultDto>("Fund types merged successfully", traceId, result.Data));
    }

    /// <summary>
    /// Reorders fund type display positions according to the supplied ID order.
    /// </summary>
    /// <param name="req">Ordered list of fund type IDs.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Reorder operation summary.</returns>
    /// <response code="200">Fund types reordered successfully.</response>
    [HttpPost("reorder")]
    [ProducesResponseType(typeof(ApiHttpResponse<ReorderFundTypesResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<ReorderFundTypesResultDto>>> Reorder(
        [FromBody] ReorderFundTypesRequest req,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new ReorderFundTypesCommand(req.OrderedIds), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Reorder fund types failed | Reason={Reason} | TraceId={TraceId}", result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<ReorderFundTypesResultDto>("Fund types reordered successfully", traceId, result.Data));
    }

    /// <summary>
    /// Returns paginated funds assigned to a specific fund type.
    /// </summary>
    /// <param name="id">Fund type identifier.</param>
    /// <param name="search">Optional search filter.</param>
    /// <param name="page">Page number (defaults to 1).</param>
    /// <param name="pageSize">Items per page (defaults to 50).</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Paginated funds belonging to the fund type.</returns>
    /// <response code="200">Type funds retrieved successfully.</response>
    /// <response code="404">Fund type not found.</response>
    [HttpGet("{id:int}/funds")]
    [ProducesResponseType(typeof(ApiHttpResponse<TypeFundsResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<TypeFundsResultDto>>> GetTypeFunds(
        int id,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetTypeFundsQuery(id, search, page, pageSize), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Get type funds failed | TypeId={Id} | Reason={Reason} | TraceId={TraceId}", id, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        if (result.Data == null)
        {
            _logger.LogWarning("Fund type not found when listing funds | TypeId={Id} | TraceId={TraceId}", id, traceId);
            return NotFound(new ApiErrorResponse("Fund type not found.", traceId));
        }

        return Ok(new ApiHttpResponse<TypeFundsResultDto>("Type funds retrieved successfully", traceId, result.Data));
    }

    /// <summary>
    /// Assigns a single fund to the specified fund type.
    /// </summary>
    /// <param name="fundId">Fund identifier.</param>
    /// <param name="typeId">Target fund type identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Fund type assignment result.</returns>
    /// <response code="200">Fund type assigned successfully.</response>
    /// <response code="404">Fund or fund type not found.</response>
    [HttpPost("funds/{fundId:int}/{typeId:int}")]
    [ProducesResponseType(typeof(ApiHttpResponse<SetFundTypeResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<SetFundTypeResultDto>>> SetFundType(
        int fundId,
        int typeId,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new SetFundTypeCommand(fundId, typeId), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Set fund type failed | FundId={FundId} | TypeId={TypeId} | Reason={Reason} | TraceId={TraceId}", fundId, typeId, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<SetFundTypeResultDto>("Fund type assigned successfully", traceId, result.Data));
    }

    /// <summary>
    /// Bulk-assigns multiple funds to a single fund type.
    /// </summary>
    /// <param name="typeId">Target fund type identifier.</param>
    /// <param name="req">Fund IDs payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Bulk assignment result summary.</returns>
    /// <response code="200">Funds assigned to type successfully.</response>
    /// <response code="404">Fund type not found.</response>
    [HttpPost("{typeId:int}/funds/bulk")]
    [ProducesResponseType(typeof(ApiHttpResponse<BulkAddFundsToTypeResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<BulkAddFundsToTypeResultDto>>> BulkAddFundsToType(
        int typeId,
        [FromBody] BulkTypeFundRequest req,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new BulkAddFundsToTypeCommand(typeId, req.FundIds), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Bulk add funds to type failed | TypeId={TypeId} | Reason={Reason} | TraceId={TraceId}", typeId, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<BulkAddFundsToTypeResultDto>("Funds added to type successfully", traceId, result.Data));
    }

    /// <summary>
    /// Moves a fund from its current effective type to a target fund type.
    /// </summary>
    /// <param name="fundId">Fund identifier.</param>
    /// <param name="req">Target fund type payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Fund type move result.</returns>
    /// <response code="200">Fund moved successfully.</response>
    /// <response code="400">Invalid move request.</response>
    /// <response code="404">Fund or target type not found.</response>
    [HttpPost("funds/{fundId:int}/move")]
    [ProducesResponseType(typeof(ApiHttpResponse<MoveFundTypeResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<MoveFundTypeResultDto>>> MoveFundType(
        int fundId,
        [FromBody] MoveFundTypeRequest req,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new MoveFundTypeCommand(fundId, req.TargetTypeId), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Move fund type failed | FundId={FundId} | TargetTypeId={TargetTypeId} | Reason={Reason} | TraceId={TraceId}", fundId, req.TargetTypeId, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<MoveFundTypeResultDto>("Fund type moved successfully", traceId, result.Data));
    }

    /// <summary>
    /// Clears a fund's manual fund type override.
    /// </summary>
    /// <param name="fundId">Fund identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Clear override result.</returns>
    /// <response code="200">Fund type override cleared successfully.</response>
    /// <response code="404">Fund not found.</response>
    [HttpDelete("funds/{fundId:int}")]
    [ProducesResponseType(typeof(ApiHttpResponse<ClearFundTypeResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiHttpResponse<ClearFundTypeResultDto>>> ClearFundType(
        int fundId,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new ClearFundTypeCommand(fundId), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Clear fund type failed | FundId={FundId} | Reason={Reason} | TraceId={TraceId}", fundId, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<ClearFundTypeResultDto>("Fund type override cleared successfully", traceId, result.Data));
    }

    /// <summary>
    /// Returns paginated audit history of fund type changes.
    /// </summary>
    /// <param name="page">Page number (defaults to 1).</param>
    /// <param name="pageSize">Items per page (defaults to 50).</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Paginated fund type change logs.</returns>
    /// <response code="200">Fund type changes retrieved successfully.</response>
    [HttpGet("changes")]
    [ProducesResponseType(typeof(ApiHttpResponse<FundTypeChangesResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<FundTypeChangesResultDto>>> GetChanges(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetFundTypeChangesQuery(page, pageSize), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Get fund type changes failed | Reason={Reason} | TraceId={TraceId}", result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<FundTypeChangesResultDto>("Fund type changes retrieved successfully", traceId, result.Data));
    }
}
