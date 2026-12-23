using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Indices.ReadServices;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Indices.Queries.GetIndices;

public sealed class GetAdminIndicesQueryHandler(IIndexAdminReadService indices) : IRequestHandler<GetAdminIndicesQuery, ApiResponse<IReadOnlyList<AdminIndexDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<AdminIndexDto>>> Handle(GetAdminIndicesQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<AdminIndexDto>>.Success(await indices.GetIndicesAsync(cancellationToken), Messages.Done);
}
