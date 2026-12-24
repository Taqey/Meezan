using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Funds.Queries.GetFundSummary;

public sealed class GetFundSummaryQueryHandler(IFundAdminReadService funds) : IRequestHandler<GetFundSummaryQuery, ApiResponse<AdminFundSummaryDto>>
{
    public async Task<ApiResponse<AdminFundSummaryDto>> Handle(GetFundSummaryQuery request, CancellationToken cancellationToken) =>
        ApiResponse<AdminFundSummaryDto>.Success(await funds.GetSummaryAsync(cancellationToken), Messages.Done);
}
