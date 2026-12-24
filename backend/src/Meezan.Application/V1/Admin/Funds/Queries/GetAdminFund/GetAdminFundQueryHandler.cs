using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Funds.ReadServices;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Funds.Queries.GetAdminFund;

public sealed class GetAdminFundQueryHandler(IFundAdminReadService funds) : IRequestHandler<GetAdminFundQuery, ApiResponse<AdminFundDto>>
{
    public async Task<ApiResponse<AdminFundDto>> Handle(GetAdminFundQuery request, CancellationToken cancellationToken) =>
        await funds.GetFundAsync(request.Code, cancellationToken) is { } fund ? ApiResponse<AdminFundDto>.Success(fund, Messages.Done) : ApiResponse<AdminFundDto>.NotFound(Messages.FundUnknown);
}
