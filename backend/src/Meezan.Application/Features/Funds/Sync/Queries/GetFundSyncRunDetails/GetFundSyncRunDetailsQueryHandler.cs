namespace Meezan.Application.Features.Funds.Sync.Queries.GetFundSyncRunDetails;

using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

public class GetFundSyncRunDetailsQueryHandler : IRequestHandler<GetFundSyncRunDetailsQuery, ApiResponse<List<FundSyncLogDetail>>>
{
    private readonly IFundSyncLogDetailRepository _detailRepo;

    public GetFundSyncRunDetailsQueryHandler(IFundSyncLogDetailRepository detailRepo)
    {
        _detailRepo = detailRepo;
    }

    public async Task<ApiResponse<List<FundSyncLogDetail>>> Handle(GetFundSyncRunDetailsQuery request, CancellationToken cancellationToken)
    {
        return ApiResponse<List<FundSyncLogDetail>>.Success(await _detailRepo.GetByLogIdAsync(request.LogId, cancellationToken));
    }
}
