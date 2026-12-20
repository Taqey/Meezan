namespace Meezan.Application.Features.Funds.Sync.Queries.GetFundSyncHistory;

using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Response;

public class GetFundSyncHistoryQueryHandler : IRequestHandler<GetFundSyncHistoryQuery, ApiResponse<SyncHistoryResultDto>>
{
    private readonly IFundSyncRunHistory _syncService;

    public GetFundSyncHistoryQueryHandler(IFundSyncRunHistory syncService)
    {
        _syncService = syncService;
    }

    public async Task<ApiResponse<SyncHistoryResultDto>> Handle(GetFundSyncHistoryQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _syncService.GetRunHistoryAsync(request.Page, request.PageSize, cancellationToken);
        return ApiResponse<SyncHistoryResultDto>.Success(new SyncHistoryResultDto(
            items,
            totalCount,
            request.Page,
            request.PageSize,
            (int)Math.Ceiling((double)totalCount / request.PageSize)));
    }
}
