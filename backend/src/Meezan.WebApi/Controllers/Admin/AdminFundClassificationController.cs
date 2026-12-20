using MediatR;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Features.Funds.Classification.Commands.AssignClassificationFund;
using Meezan.Application.Features.Funds.Classification.Commands.BulkAddClassificationFunds;
using Meezan.Application.Features.Funds.Classification.Commands.BulkRemoveClassificationFunds;
using Meezan.Application.Features.Funds.Classification.Commands.CreateClassificationNode;
using Meezan.Application.Features.Funds.Classification.Commands.DeleteClassificationNode;
using Meezan.Application.Features.Funds.Classification.Commands.MergeClassificationNodes;
using Meezan.Application.Features.Funds.Classification.Commands.MoveClassificationNode;
using Meezan.Application.Features.Funds.Classification.Commands.ReclassifyUnclassified;
using Meezan.Application.Features.Funds.Classification.Commands.ResetClassificationFundAssignment;
using Meezan.Application.Features.Funds.Classification.Commands.RestoreClassificationNode;
using Meezan.Application.Features.Funds.Classification.Commands.SeedMigrateClassification;
using Meezan.Application.Features.Funds.Classification.Commands.UpdateClassificationNode;
using Meezan.Application.Features.Funds.Classification.Dtos;
using Meezan.Application.Features.Funds.Classification.Queries.GetAdminClassificationTree;
using Meezan.Application.Features.Funds.Classification.Queries.GetClassificationBackup;
using Meezan.Application.Features.Funds.Classification.Queries.GetClassificationChanges;
using Meezan.Application.Features.Funds.Classification.Queries.GetClassificationDeletePreview;
using Meezan.Application.Features.Funds.Classification.Queries.GetClassificationReview;
using Meezan.Application.Features.Funds.Classification.Queries.GetNodeFunds;
using Meezan.Domain.Entities;
using Meezan.WebApi.Common;
using Meezan.WebApi.Contracts.Classification;
using Meezan.WebApi.Contracts.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Admin;

/// <summary>
/// Admin API for managing the flexible fund classification tree, node operations, reviews, and backups.
/// </summary>
[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/admin/funds/classification")]
public class AdminFundClassificationController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AdminFundClassificationController> _logger;

    public AdminFundClassificationController(
        IMediator mediator,
        ILogger<AdminFundClassificationController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Runs the seed and migration workflow for the flexible classification tree.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Migration report summary.</returns>
    /// <response code="200">Classification seed migration completed successfully.</response>
    [HttpPost("seed-migrate")]
    [ProducesResponseType(typeof(ApiHttpResponse<ClassificationMigrationReport>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<ClassificationMigrationReport>>> SeedMigrate(CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new SeedMigrateClassificationCommand(), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Seed migrate classification failed | Reason={Reason} | TraceId={TraceId}", result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<ClassificationMigrationReport>("Classification migration completed successfully", traceId, result.Data));
    }

    /// <summary>
    /// Returns the admin classification node tree.
    /// </summary>
    /// <param name="includeDeleted">Whether to include soft-deleted nodes.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Paginated list of classification nodes.</returns>
    /// <response code="200">Classification tree retrieved successfully.</response>
    [HttpGet("tree")]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<AdminClassificationNodeDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<AdminClassificationNodeDto>>>> GetTree(
        [FromQuery] bool includeDeleted = false,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetAdminClassificationTreeQuery(includeDeleted), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Get admin classification tree failed | Reason={Reason} | TraceId={TraceId}", result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        var items = result.Data ?? new List<AdminClassificationNodeDto>();
        return Ok(new ApiHttpResponse<PaginationDto<AdminClassificationNodeDto>>(
            Message: items.Count == 0 ? "No classification nodes found" : "Classification tree retrieved successfully",
            TraceId: traceId,
            Data: new PaginationDto<AdminClassificationNodeDto>
            {
                TotalItems = items.Count,
                TotalPages = items.Count == 0 ? 0 : 1,
                Items = items
            }));
    }

    /// <summary>
    /// Creates a new classification node.
    /// </summary>
    /// <param name="req">Node creation payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Created node details.</returns>
    /// <response code="200">Classification node created successfully.</response>
    [HttpPost("nodes")]
    [ProducesResponseType(typeof(ApiHttpResponse<CreateClassificationNodeResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<CreateClassificationNodeResultDto>>> CreateNode(
        [FromBody] CreateNodeRequest req,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var cmd = new CreateClassificationNodeCommand
        {
            ParentId = req.ParentId,
            Slug = req.Slug,
            NameAr = req.NameAr,
            NameEn = req.NameEn,
            Icon = req.Icon,
            Color = req.Color,
            DisplayOrder = req.DisplayOrder,
            IsVisible = req.IsVisible,
            RequiresChildSelection = req.RequiresChildSelection,
            ChildrenLabelAr = req.ChildrenLabelAr,
            ChildrenLabelEn = req.ChildrenLabelEn,
            AutoRuleJson = req.AutoRuleJson,
            AutoClassificationEnabled = req.AutoClassificationEnabled,
            FundDisposition = req.FundDisposition
        };

        var result = await _mediator.Send(cmd, ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Create classification node failed | Slug={Slug} | Reason={Reason} | TraceId={TraceId}", req.Slug, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<CreateClassificationNodeResultDto>("Classification node created successfully", traceId, result.Data));
    }

    /// <summary>
    /// Updates an existing classification node.
    /// </summary>
    /// <param name="id">Node identifier.</param>
    /// <param name="req">Updated node properties.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Updated classification node DTO.</returns>
    /// <response code="200">Classification node updated successfully.</response>
    [HttpPatch("nodes/{id:int}")]
    [ProducesResponseType(typeof(ApiHttpResponse<AdminClassificationNodeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<AdminClassificationNodeDto>>> UpdateNode(
        int id,
        [FromBody] UpdateNodeRequest req,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var cmd = new UpdateClassificationNodeCommand
        {
            Id = id,
            Slug = req.Slug,
            NameAr = req.NameAr,
            NameEn = req.NameEn,
            Icon = req.Icon,
            Color = req.Color,
            DisplayOrder = req.DisplayOrder,
            IsVisible = req.IsVisible,
            RequiresChildSelection = req.RequiresChildSelection,
            ChildrenLabelAr = req.ChildrenLabelAr,
            ChildrenLabelEn = req.ChildrenLabelEn,
            AutoRuleJson = req.AutoRuleJson,
            AutoClassificationEnabled = req.AutoClassificationEnabled
        };

        var result = await _mediator.Send(cmd, ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Update classification node failed | Id={Id} | Reason={Reason} | TraceId={TraceId}", id, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<AdminClassificationNodeDto>("Classification node updated successfully", traceId, result.Data));
    }

    /// <summary>
    /// Moves a classification node under a new parent node.
    /// </summary>
    /// <param name="id">Node identifier to move.</param>
    /// <param name="req">New parent node payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Updated classification node DTO.</returns>
    /// <response code="200">Classification node moved successfully.</response>
    [HttpPost("nodes/{id:int}/move")]
    [ProducesResponseType(typeof(ApiHttpResponse<AdminClassificationNodeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<AdminClassificationNodeDto>>> MoveNode(
        int id,
        [FromBody] MoveNodeRequest req,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new MoveClassificationNodeCommand(id, req.NewParentId), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Move classification node failed | Id={Id} | Reason={Reason} | TraceId={TraceId}", id, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<AdminClassificationNodeDto>("Classification node moved successfully", traceId, result.Data));
    }

    /// <summary>
    /// Merges one classification node into another target node.
    /// </summary>
    /// <param name="req">Source and target node IDs.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Merge operation summary.</returns>
    /// <response code="200">Classification nodes merged successfully.</response>
    [HttpPost("nodes/merge")]
    [ProducesResponseType(typeof(ApiHttpResponse<MergeClassificationNodesResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<MergeClassificationNodesResultDto>>> MergeNodes(
        [FromBody] MergeNodesRequest req,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new MergeClassificationNodesCommand(req.SourceId, req.TargetId), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Merge classification nodes failed | Source={SourceId} | Target={TargetId} | Reason={Reason} | TraceId={TraceId}", req.SourceId, req.TargetId, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<MergeClassificationNodesResultDto>("Classification nodes merged successfully", traceId, result.Data));
    }

    /// <summary>
    /// Previews the impact of deleting a classification node.
    /// </summary>
    /// <param name="id">Node identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Delete preview details.</returns>
    /// <response code="200">Delete preview generated successfully.</response>
    [HttpGet("nodes/{id:int}/delete-preview")]
    [ProducesResponseType(typeof(ApiHttpResponse<ClassificationDeletePreviewDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<ClassificationDeletePreviewDto>>> DeletePreview(
        int id,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetClassificationDeletePreviewQuery(id), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Classification delete preview failed | Id={Id} | Reason={Reason} | TraceId={TraceId}", id, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<ClassificationDeletePreviewDto>("Delete preview retrieved successfully", traceId, result.Data));
    }

    /// <summary>
    /// Deletes a classification node with optional fund/child reassignment rules.
    /// </summary>
    /// <param name="id">Node identifier.</param>
    /// <param name="confirm">Must be true to perform deletion.</param>
    /// <param name="moveFundsToNodeId">Optional destination node ID for reassigned funds.</param>
    /// <param name="resetFundsToAuto">Whether to reset affected funds to automatic classification.</param>
    /// <param name="moveChildrenToNodeId">Optional new parent node ID for child nodes.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Deletion result summary.</returns>
    /// <response code="200">Classification node deletion processed successfully.</response>
    [HttpDelete("nodes/{id:int}")]
    [ProducesResponseType(typeof(ApiHttpResponse<DeleteClassificationNodeResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<DeleteClassificationNodeResultDto>>> DeleteNode(
        int id,
        [FromQuery] bool confirm = false,
        [FromQuery] int? moveFundsToNodeId = null,
        [FromQuery] bool resetFundsToAuto = false,
        [FromQuery] int? moveChildrenToNodeId = null,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var cmd = new DeleteClassificationNodeCommand(id, confirm, moveFundsToNodeId, resetFundsToAuto, moveChildrenToNodeId);
        var result = await _mediator.Send(cmd, ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Delete classification node failed | Id={Id} | Reason={Reason} | TraceId={TraceId}", id, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<DeleteClassificationNodeResultDto>("Classification node deletion processed successfully", traceId, result.Data));
    }

    /// <summary>
    /// Restores a previously soft-deleted classification node.
    /// </summary>
    /// <param name="id">Node identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Restored classification node DTO.</returns>
    /// <response code="200">Classification node restored successfully.</response>
    [HttpPost("nodes/{id:int}/restore")]
    [ProducesResponseType(typeof(ApiHttpResponse<AdminClassificationNodeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<AdminClassificationNodeDto>>> RestoreNode(
        int id,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new RestoreClassificationNodeCommand(id), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Restore classification node failed | Id={Id} | Reason={Reason} | TraceId={TraceId}", id, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<AdminClassificationNodeDto>("Classification node restored successfully", traceId, result.Data));
    }

    /// <summary>
    /// Returns paginated funds assigned to a classification node.
    /// </summary>
    /// <param name="id">Node identifier.</param>
    /// <param name="search">Optional search term.</param>
    /// <param name="source">Optional classification source filter.</param>
    /// <param name="page">Page number (defaults to 1).</param>
    /// <param name="pageSize">Items per page (defaults to 25).</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Paginated funds assigned to the node.</returns>
    /// <response code="200">Node funds retrieved successfully.</response>
    [HttpGet("nodes/{id:int}/funds")]
    [ProducesResponseType(typeof(ApiHttpResponse<GetNodeFundsResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<GetNodeFundsResultDto>>> GetNodeFunds(
        int id,
        [FromQuery] string? search,
        [FromQuery] string? source,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetNodeFundsQuery(id, search, source, page, pageSize), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Get node funds failed | NodeId={Id} | Reason={Reason} | TraceId={TraceId}", id, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<GetNodeFundsResultDto>("Node funds retrieved successfully", traceId, result.Data));
    }

    /// <summary>
    /// Bulk-adds multiple funds to a classification node.
    /// </summary>
    /// <param name="id">Target node identifier.</param>
    /// <param name="req">Fund IDs payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Bulk add result summary.</returns>
    /// <response code="200">Funds added to node successfully.</response>
    [HttpPost("nodes/{id:int}/funds/bulk")]
    [ProducesResponseType(typeof(ApiHttpResponse<BulkAddFundsResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<BulkAddFundsResultDto>>> BulkAddFunds(
        int id,
        [FromBody] BulkFundIdsRequest req,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new BulkAddClassificationFundsCommand(id, req.FundIds), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Bulk add classification funds failed | NodeId={Id} | Reason={Reason} | TraceId={TraceId}", id, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<BulkAddFundsResultDto>("Funds added to classification node successfully", traceId, result.Data));
    }

    /// <summary>
    /// Bulk-removes multiple funds from a classification node with optional reassignment.
    /// </summary>
    /// <param name="id">Source node identifier.</param>
    /// <param name="req">Removal and optional destination payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Bulk remove result summary.</returns>
    /// <response code="200">Funds removed from node successfully.</response>
    [HttpDelete("nodes/{id:int}/funds/bulk")]
    [ProducesResponseType(typeof(ApiHttpResponse<BulkRemoveFundsResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<BulkRemoveFundsResultDto>>> BulkRemoveFunds(
        int id,
        [FromBody] BulkRemoveRequest req,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var cmd = new BulkRemoveClassificationFundsCommand(id, req.FundIds, req.DestinationNodeId, req.ResetToAuto);
        var result = await _mediator.Send(cmd, ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Bulk remove classification funds failed | NodeId={Id} | Reason={Reason} | TraceId={TraceId}", id, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<BulkRemoveFundsResultDto>("Funds removed from classification node successfully", traceId, result.Data));
    }

    /// <summary>
    /// Manually assigns a fund to a classification node.
    /// </summary>
    /// <param name="fundId">Fund identifier.</param>
    /// <param name="req">Target node ID and optional reason.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Assignment result summary.</returns>
    /// <response code="200">Fund assigned to node successfully.</response>
    [HttpPost("funds/{fundId:int}/assign")]
    [ProducesResponseType(typeof(ApiHttpResponse<AssignClassificationFundResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<AssignClassificationFundResultDto>>> AssignFund(
        int fundId,
        [FromBody] AssignFundRequest req,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new AssignClassificationFundCommand(fundId, req.NodeId, req.Reason), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Assign classification fund failed | FundId={FundId} | NodeId={NodeId} | Reason={Reason} | TraceId={TraceId}", fundId, req.NodeId, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<AssignClassificationFundResultDto>("Fund assigned successfully", traceId, result.Data));
    }

    /// <summary>
    /// Resets a fund's manual classification assignment back to automatic rules.
    /// </summary>
    /// <param name="fundId">Fund identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Reset assignment result summary.</returns>
    /// <response code="200">Fund assignment reset successfully.</response>
    [HttpDelete("funds/{fundId:int}/assign")]
    [ProducesResponseType(typeof(ApiHttpResponse<ResetClassificationFundAssignmentResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<ResetClassificationFundAssignmentResultDto>>> ResetFundAssign(
        int fundId,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new ResetClassificationFundAssignmentCommand(fundId), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Reset classification fund assignment failed | FundId={FundId} | Reason={Reason} | TraceId={TraceId}", fundId, result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<ResetClassificationFundAssignmentResultDto>("Fund assignment reset successfully", traceId, result.Data));
    }

    /// <summary>
    /// Returns classification review queues for unclassified or conflicting funds.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Classification review report.</returns>
    /// <response code="200">Classification review retrieved successfully.</response>
    [HttpGet("review")]
    [ProducesResponseType(typeof(ApiHttpResponse<ClassificationReviewDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<ClassificationReviewDto>>> GetReview(CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetClassificationReviewQuery(), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Get classification review failed | Reason={Reason} | TraceId={TraceId}", result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<ClassificationReviewDto>("Classification review retrieved successfully", traceId, result.Data));
    }

    /// <summary>
    /// Re-runs automatic classification rules on currently unclassified funds.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Reclassification run summary.</returns>
    /// <response code="200">Reclassification completed successfully.</response>
    [HttpPost("reclassify-unclassified")]
    [ProducesResponseType(typeof(ApiHttpResponse<ReclassifyResult>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<ReclassifyResult>>> Reclassify(CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new ReclassifyUnclassifiedCommand(), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Reclassify unclassified funds failed | Reason={Reason} | TraceId={TraceId}", result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<ReclassifyResult>("Reclassification completed successfully", traceId, result.Data));
    }

    /// <summary>
    /// Returns paginated audit logs of classification changes.
    /// </summary>
    /// <param name="fundId">Optional fund ID filter.</param>
    /// <param name="nodeId">Optional node ID filter.</param>
    /// <param name="action">Optional change action filter.</param>
    /// <param name="page">Page number (defaults to 1).</param>
    /// <param name="pageSize">Items per page (defaults to 50).</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Paginated classification change history.</returns>
    /// <response code="200">Classification changes retrieved successfully.</response>
    [HttpGet("changes")]
    [ProducesResponseType(typeof(ApiHttpResponse<ClassificationChangesResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<ClassificationChangesResultDto>>> GetChanges(
        [FromQuery] int? fundId,
        [FromQuery] int? nodeId,
        [FromQuery] ClassificationChangeAction? action,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetClassificationChangesQuery(fundId, nodeId, action, page, pageSize), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Get classification changes failed | Reason={Reason} | TraceId={TraceId}", result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        return Ok(new ApiHttpResponse<ClassificationChangesResultDto>("Classification changes retrieved successfully", traceId, result.Data));
    }

    /// <summary>
    /// Returns backup snapshots of fund classification assignments.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Paginated list of classification backup rows.</returns>
    /// <response code="200">Classification backups retrieved successfully.</response>
    [HttpGet("backup")]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<FundClassificationBackup>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<FundClassificationBackup>>>> GetBackup(CancellationToken ct = default)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var result = await _mediator.Send(new GetClassificationBackupQuery(), ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Get classification backup failed | Reason={Reason} | TraceId={TraceId}", result.Message, traceId);
            return result.ToErrorActionResult(traceId);
        }

        var items = result.Data ?? new List<FundClassificationBackup>();
        return Ok(new ApiHttpResponse<PaginationDto<FundClassificationBackup>>(
            Message: items.Count == 0 ? "No backups found" : "Classification backups retrieved successfully",
            TraceId: traceId,
            Data: new PaginationDto<FundClassificationBackup>
            {
                TotalItems = items.Count,
                TotalPages = items.Count == 0 ? 0 : 1,
                Items = items
            }));
    }
}
