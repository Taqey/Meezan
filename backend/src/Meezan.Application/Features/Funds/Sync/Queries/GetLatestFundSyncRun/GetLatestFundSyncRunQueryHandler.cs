namespace Meezan.Application.Features.Funds.Sync.Queries.GetLatestFundSyncRun;

using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

public class GetLatestFundSyncRunQueryHandler : IRequestHandler<GetLatestFundSyncRunQuery, ApiResponse<FundSyncLog?>>
{
    private readonly IFundSyncRunHistory _syncService;

    public GetLatestFundSyncRunQueryHandler(IFundSyncRunHistory syncService)
    {
        _syncService = syncService;
    }

    public async Task<ApiResponse<FundSyncLog?>> Handle(GetLatestFundSyncRunQuery request, CancellationToken cancellationToken)
    {
        return ApiResponse<FundSyncLog?>.Success(await _syncService.GetLatestRunAsync(cancellationToken));
    }
}
