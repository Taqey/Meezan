using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Market;
using Meezan.Application.V1.Market.ReadServices;

namespace Meezan.Application.V1.Market.Queries.GetFund;

public sealed class GetFundQueryHandler(IFundReadService funds, ICurrentUser currentUser) : IRequestHandler<GetFundQuery, ApiResponse<FundDetailDto>>
{
    public async Task<ApiResponse<FundDetailDto>> Handle(GetFundQuery request, CancellationToken cancellationToken)
    {
        if (await funds.GetAsync(request.Code, cancellationToken) is not { } fund) return ApiResponse<FundDetailDto>.NotFound(Messages.FundUnknown);
        return ApiResponse<FundDetailDto>.Success(currentUser.UserId is { } userId ? fund with { IsFavourite = await funds.IsFavouriteAsync(userId, fund.Code, cancellationToken) } : fund, Messages.Done);
    }
}
