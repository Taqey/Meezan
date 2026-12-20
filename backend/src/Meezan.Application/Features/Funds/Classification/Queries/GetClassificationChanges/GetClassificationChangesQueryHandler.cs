using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Classification.Queries.GetClassificationChanges;

public sealed class GetClassificationChangesQueryHandler : IRequestHandler<GetClassificationChangesQuery, ApiResponse<ClassificationChangesResultDto>>
{
    private readonly IFundClassificationChangeLogRepository _repo;

    public GetClassificationChangesQueryHandler(IFundClassificationChangeLogRepository repo)
    {
        _repo = repo;
    }

    public async Task<ApiResponse<ClassificationChangesResultDto>> Handle(GetClassificationChangesQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _repo.QueryPagedAsync(
            request.FundId,
            request.NodeId,
            request.Action,
            request.Page,
            request.PageSize,
            cancellationToken);

        return ApiResponse<ClassificationChangesResultDto>.Success(new ClassificationChangesResultDto
        {
            Items = items,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize)
        });
    }
}
