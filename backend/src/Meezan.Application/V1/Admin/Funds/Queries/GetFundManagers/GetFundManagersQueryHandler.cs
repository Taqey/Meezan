using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Funds.ReadServices;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Funds.Queries.GetFundManagers;

public sealed class GetFundManagersQueryHandler(IFundAdminReadService funds) : IRequestHandler<GetFundManagersQuery, ApiResponse<IReadOnlyList<AdminManagerDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<AdminManagerDto>>> Handle(GetFundManagersQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<AdminManagerDto>>.Success(await funds.GetManagersAsync(cancellationToken), Messages.Done);
}
