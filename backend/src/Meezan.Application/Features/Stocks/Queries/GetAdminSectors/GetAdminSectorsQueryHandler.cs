using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Stocks.Queries.GetAdminSectors;

public sealed class GetAdminSectorsQueryHandler(IStockAdminReadService stocks) : IRequestHandler<GetAdminSectorsQuery, ApiResponse<IReadOnlyList<AdminSectorDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<AdminSectorDto>>> Handle(GetAdminSectorsQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<AdminSectorDto>>.Success(await stocks.GetSectorsAsync(cancellationToken), Messages.Done);
}
