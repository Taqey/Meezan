using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Funds.Listing.Dtos;
using Meezan.Application.Features.Funds.Listing.Queries.GetFunds;

namespace Meezan.Application.Common.Interfaces.ReadServices.Funds;

public interface IFundsListReadService
{
    Task<ApiResponse<FundListResultDto>> GetFundsAsync(
        GetFundsQuery request,
        CancellationToken cancellationToken = default);
}
