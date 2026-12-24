using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Indices.Common.Dtos;

namespace Meezan.Application.Features.Indices.Queries.GetIndices;

public sealed class GetIndicesQueryHandler(IStockReadService stocks) : IRequestHandler<GetIndicesQuery, ApiResponse<IReadOnlyList<IndexRowDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<IndexRowDto>>> Handle(GetIndicesQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<IndexRowDto>>.Success(await stocks.GetIndicesAsync(cancellationToken), Messages.Done);
}
