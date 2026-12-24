using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.DataSources.Queries.GetStorageHealth;

public sealed class GetStorageHealthQueryHandler(ISystemAdminReadService system) : IRequestHandler<GetStorageHealthQuery, ApiResponse<StorageHealthDto>>
{
    public async Task<ApiResponse<StorageHealthDto>> Handle(GetStorageHealthQuery request, CancellationToken cancellationToken) =>
        ApiResponse<StorageHealthDto>.Success(await system.GetHealthAsync(cancellationToken), Messages.Done);
}
