using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Stocks.Common.Dtos;
using Meezan.Application.Features.Stocks.Common.Helpers;

namespace Meezan.Application.Features.Stocks.Queries.GetSectors;

public sealed class GetSectorsQueryHandler(IStockReadService stocks) : IRequestHandler<GetSectorsQuery, ApiResponse<IReadOnlyList<SectorRowDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<SectorRowDto>>> Handle(GetSectorsQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<SectorRowDto>>.Success(SectorRows.WithNumbers(await stocks.GetSectorsAsync(cancellationToken), await stocks.GetAllAsync(cancellationToken)), Messages.Done);
}
