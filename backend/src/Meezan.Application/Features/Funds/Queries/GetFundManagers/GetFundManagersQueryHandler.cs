using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Funds.Queries.GetFundManagers;

public sealed class GetFundManagersQueryHandler(IFundAdminReadService funds) : IRequestHandler<GetFundManagersQuery, ApiResponse<IReadOnlyList<AdminManagerDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<AdminManagerDto>>> Handle(GetFundManagersQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<AdminManagerDto>>.Success(await funds.GetManagersAsync(cancellationToken), Messages.Done);
}
