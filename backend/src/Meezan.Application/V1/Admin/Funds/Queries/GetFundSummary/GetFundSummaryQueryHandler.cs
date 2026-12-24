using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Funds.ReadServices;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Funds.Queries.GetFundSummary;

public sealed class GetFundSummaryQueryHandler(IFundAdminReadService funds) : IRequestHandler<GetFundSummaryQuery, ApiResponse<AdminFundSummaryDto>>
{
    public async Task<ApiResponse<AdminFundSummaryDto>> Handle(GetFundSummaryQuery request, CancellationToken cancellationToken) =>
        ApiResponse<AdminFundSummaryDto>.Success(await funds.GetSummaryAsync(cancellationToken), Messages.Done);
}
