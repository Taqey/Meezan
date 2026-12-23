using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Jobs.ReadServices;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Jobs.Queries.GetHealth;

public sealed class GetHealthQueryHandler(ISystemAdminReadService system) : IRequestHandler<GetHealthQuery, ApiResponse<StorageHealthDto>>
{
    public async Task<ApiResponse<StorageHealthDto>> Handle(GetHealthQuery request, CancellationToken cancellationToken) =>
        ApiResponse<StorageHealthDto>.Success(await system.GetHealthAsync(cancellationToken), Messages.Done);
}
