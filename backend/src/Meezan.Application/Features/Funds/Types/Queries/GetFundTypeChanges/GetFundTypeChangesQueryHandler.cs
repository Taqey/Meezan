using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Types.Queries.GetFundTypeChanges;

public sealed class GetFundTypeChangesQueryHandler : IRequestHandler<GetFundTypeChangesQuery, ApiResponse<FundTypeChangesResultDto>>
{
    private readonly IFundTypeChangeLogRepository _changeLogRepo;

    public GetFundTypeChangesQueryHandler(IFundTypeChangeLogRepository changeLogRepo)
    {
        _changeLogRepo = changeLogRepo;
    }

    public async Task<ApiResponse<FundTypeChangesResultDto>> Handle(GetFundTypeChangesQuery request, CancellationToken cancellationToken)
    {
        var (items, total) = await _changeLogRepo.QueryPagedAsync(request.Page, request.PageSize, cancellationToken);
        return ApiResponse<FundTypeChangesResultDto>.Success(new FundTypeChangesResultDto(
            items,
            total,
            request.Page,
            request.PageSize,
            (int)Math.Ceiling(total / (double)request.PageSize)
        ));
    }
}
