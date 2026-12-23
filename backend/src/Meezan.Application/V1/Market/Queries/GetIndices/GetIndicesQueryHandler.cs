using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Market;
using Meezan.Application.V1.Market.ReadServices;

namespace Meezan.Application.V1.Market.Queries.GetIndices;

public sealed class GetIndicesQueryHandler(IStockReadService stocks) : IRequestHandler<GetIndicesQuery, ApiResponse<IReadOnlyList<IndexRowDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<IndexRowDto>>> Handle(GetIndicesQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<IndexRowDto>>.Success(await stocks.GetIndicesAsync(cancellationToken), Messages.Done);
}
