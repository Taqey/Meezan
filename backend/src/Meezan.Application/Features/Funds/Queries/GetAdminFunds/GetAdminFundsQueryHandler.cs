using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Funds.Common.Models;

namespace Meezan.Application.Features.Funds.Queries.GetAdminFunds;

public sealed class GetAdminFundsQueryHandler(IFundAdminReadService funds) : IRequestHandler<GetAdminFundsQuery, ApiResponse<PageDto<AdminFundRowDto>>>
{
    public async Task<ApiResponse<PageDto<AdminFundRowDto>>> Handle(GetAdminFundsQuery request, CancellationToken cancellationToken)
    {
        var filter = new AdminFundFilter(request.Q, request.Category, request.Manager, request.Shariah, request.Active, request.NeedsReview, request.Page, request.PageSize);
        return ApiResponse<PageDto<AdminFundRowDto>>.Success(await funds.GetFundsAsync(filter, cancellationToken), Messages.Done);
    }
}
