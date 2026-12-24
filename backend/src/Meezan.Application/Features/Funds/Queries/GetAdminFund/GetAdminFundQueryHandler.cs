using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Funds.Queries.GetAdminFund;

public sealed class GetAdminFundQueryHandler(IFundAdminReadService funds) : IRequestHandler<GetAdminFundQuery, ApiResponse<AdminFundDto>>
{
    public async Task<ApiResponse<AdminFundDto>> Handle(GetAdminFundQuery request, CancellationToken cancellationToken) =>
        await funds.GetFundAsync(request.Code, cancellationToken) is { } fund ? ApiResponse<AdminFundDto>.Success(fund, Messages.Done) : ApiResponse<AdminFundDto>.NotFound(Messages.FundUnknown);
}
