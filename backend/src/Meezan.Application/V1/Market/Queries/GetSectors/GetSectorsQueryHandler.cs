using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Market;
using Meezan.Application.V1.Market.Helpers;
using Meezan.Application.V1.Market.ReadServices;

namespace Meezan.Application.V1.Market.Queries.GetSectors;

public sealed class GetSectorsQueryHandler(IStockReadService stocks) : IRequestHandler<GetSectorsQuery, ApiResponse<IReadOnlyList<SectorRowDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<SectorRowDto>>> Handle(GetSectorsQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<SectorRowDto>>.Success(SectorRows.WithNumbers(await stocks.GetSectorsAsync(cancellationToken), await stocks.GetAllAsync(cancellationToken)), Messages.Done);
}
