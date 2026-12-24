using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Indices.Queries.GetAdminIndices;

public sealed class GetAdminIndicesQueryHandler(IIndexAdminReadService indices) : IRequestHandler<GetAdminIndicesQuery, ApiResponse<IReadOnlyList<AdminIndexDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<AdminIndexDto>>> Handle(GetAdminIndicesQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<AdminIndexDto>>.Success(await indices.GetIndicesAsync(cancellationToken), Messages.Done);
}
