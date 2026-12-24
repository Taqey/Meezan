using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Funds.Queries.GetFund;

public sealed class GetFundQueryHandler(IFundReadService funds, ICurrentUser currentUser) : IRequestHandler<GetFundQuery, ApiResponse<FundDetailDto>>
{
    public async Task<ApiResponse<FundDetailDto>> Handle(GetFundQuery request, CancellationToken cancellationToken)
    {
        if (await funds.GetAsync(request.Code, cancellationToken) is not { } fund) return ApiResponse<FundDetailDto>.NotFound(Messages.FundUnknown);
        return ApiResponse<FundDetailDto>.Success(currentUser.UserId is { } userId ? fund with { IsFavourite = await funds.IsFavouriteAsync(userId, fund.Code, cancellationToken) } : fund, Messages.Done);
    }
}
