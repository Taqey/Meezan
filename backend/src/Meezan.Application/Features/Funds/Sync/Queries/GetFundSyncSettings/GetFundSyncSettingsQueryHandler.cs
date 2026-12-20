namespace Meezan.Application.Features.Funds.Sync.Queries.GetFundSyncSettings;

using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

public class GetFundSyncSettingsQueryHandler : IRequestHandler<GetFundSyncSettingsQuery, ApiResponse<FundSyncSettings>>
{
    private readonly IFundSyncSettingsRepository _settingsRepo;

    public GetFundSyncSettingsQueryHandler(IFundSyncSettingsRepository settingsRepo)
    {
        _settingsRepo = settingsRepo;
    }

    public async Task<ApiResponse<FundSyncSettings>> Handle(GetFundSyncSettingsQuery request, CancellationToken cancellationToken)
    {
        return ApiResponse<FundSyncSettings>.Success(await _settingsRepo.GetAsync(cancellationToken) ?? new FundSyncSettings { Id = 1 });
    }
}
