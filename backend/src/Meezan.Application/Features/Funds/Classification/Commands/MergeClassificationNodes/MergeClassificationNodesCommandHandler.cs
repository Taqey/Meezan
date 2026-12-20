using MediatR;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Common.Results;
using Meezan.Application.Features.Funds.Classification.Services;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Funds.Classification.Commands.MergeClassificationNodes;

public sealed class MergeClassificationNodesCommandHandler : IRequestHandler<MergeClassificationNodesCommand, ApiResponse<MergeClassificationNodesResultDto>>
{
    private readonly IFundClassificationNodeRepository _nodeRepo;
    private readonly IFundClassificationOverrideRepository _overrideRepo;
    private readonly IFundClassificationChangeLogRepository _changeLogRepo;
    private readonly IFundClassificationService _classification;
    private readonly IUnitOfWork _unitOfWork;

    public MergeClassificationNodesCommandHandler(
        IFundClassificationNodeRepository nodeRepo,
        IFundClassificationOverrideRepository overrideRepo,
        IFundClassificationChangeLogRepository changeLogRepo,
        IFundClassificationService classification,
        IUnitOfWork unitOfWork)
    {
        _nodeRepo = nodeRepo;
        _overrideRepo = overrideRepo;
        _changeLogRepo = changeLogRepo;
        _classification = classification;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<MergeClassificationNodesResultDto>> Handle(MergeClassificationNodesCommand request, CancellationToken cancellationToken)
    {
        if (request.SourceId == request.TargetId)
            return ApiResponse<MergeClassificationNodesResultDto>.Failure("المصدر والهدف متماثلان.", ErrorType.Validation);

        var source = await _nodeRepo.GetByIdAsync(request.SourceId, includeDeleted: true, cancellationToken);
        var target = await _nodeRepo.GetByIdAsync(request.TargetId, includeDeleted: true, cancellationToken);
        if (source == null || target == null)
            return ApiResponse<MergeClassificationNodesResultDto>.NotFound("Source or target node not found.");

        if (source.IsDeleted || target.IsDeleted)
            return ApiResponse<MergeClassificationNodesResultDto>.Failure("لا يمكن دمج عقد محذوفة.", ErrorType.Validation);

        var desc = await _classification.GetDescendantIdsAsync(source.Id, cancellationToken);
        if (desc.Contains(target.Id))
            return ApiResponse<MergeClassificationNodesResultDto>.Failure("لا يمكن الدمج في عقدة بنت (دورة).", ErrorType.Validation);

        var allNodes = await _nodeRepo.GetAllAsync(includeDeleted: true, cancellationToken);
        var byParent = allNodes.Where(n => n.ParentId.HasValue).GroupBy(n => n.ParentId!.Value)
            .ToDictionary(g => g.Key, g => g.ToList());

        var children = byParent.TryGetValue(source.Id, out var kids) ? kids : new List<FundClassificationNode>();
        var now = DateTime.UtcNow;

        foreach (var c in children)
        {
            c.ParentId = target.Id;
            c.Level = target.Level + 1;
            c.UpdatedAt = now;
            c.UpdatedBy = "admin";
            ClassificationSubtreeLevelUpdater.FixSubtreeLevels(c.Id, target.Level + 1, byParent, now);
            _nodeRepo.Update(c);
        }

        var sourceRows = await _overrideRepo.GetByNodeIdAsync(source.Id, cancellationToken);
        int moved = 0;
        var fundsHandled = new HashSet<int>();

        foreach (var row in sourceRows.Where(o => o.Action == ClassificationOverrideAction.Include && !string.Equals(o.CreatedBy, "AutoSync", StringComparison.OrdinalIgnoreCase)))
        {
            var otherOverrides = await _overrideRepo.GetByFundIdAsync(row.FundId, cancellationToken);
            bool hasOther = otherOverrides.Any(o => o.NodeId != source.Id && o.Action == ClassificationOverrideAction.Include && o.CreatedBy != "AutoSync");
            if (hasOther)
            {
                _overrideRepo.Delete(row);
                continue;
            }

            row.NodeId = target.Id;
            _overrideRepo.Update(row);
            moved++;
        }

        var autoRows = sourceRows.Where(o => o.CreatedBy == "AutoSync").ToList();
        _overrideRepo.DeleteRange(autoRows);

        source.IsDeleted = true;
        source.DeletedAt = now;
        source.DeletedReason = $"Merged into '{target.NameAr}'";
        source.UpdatedAt = now;
        source.UpdatedBy = "admin";
        _nodeRepo.Update(source);

        await _changeLogRepo.AddAsync(new FundClassificationChangeLog
        {
            FundId = null,
            Node = target,
            Action = ClassificationChangeAction.NodeMerged,
            PerformedBy = "admin",
            Reason = $"دُمج '{source.NameAr}' في '{target.NameAr}' (نُقل {moved} تعييناً)",
            CreatedAt = now
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<MergeClassificationNodesResultDto>.Success(new MergeClassificationNodesResultDto
        {
            Message = "Nodes merged",
            MovedAssignments = moved,
            MovedChildren = children.Count
        });
    }
}
