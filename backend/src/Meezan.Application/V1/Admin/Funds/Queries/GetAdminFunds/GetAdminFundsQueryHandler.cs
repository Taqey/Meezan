using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Funds.ReadServices;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;
using Meezan.Application.V1.Contracts.Common;

namespace Meezan.Application.V1.Admin.Funds.Queries.GetAdminFunds;

public sealed class GetAdminFundsQueryHandler(IFundAdminReadService funds) : IRequestHandler<GetAdminFundsQuery, ApiResponse<PageDto<AdminFundRowDto>>>
{
    public async Task<ApiResponse<PageDto<AdminFundRowDto>>> Handle(GetAdminFundsQuery request, CancellationToken cancellationToken)
    {
        var filter = new AdminFundFilter(request.Q, request.Category, request.Manager, request.Shariah, request.Active, request.NeedsReview, request.Page, request.PageSize);
        return ApiResponse<PageDto<AdminFundRowDto>>.Success(await funds.GetFundsAsync(filter, cancellationToken), Messages.Done);
    }
}
