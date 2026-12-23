using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Stocks.ReadServices;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Stocks.Queries.GetSectors;

public sealed class GetAdminSectorsQueryHandler(IStockAdminReadService stocks) : IRequestHandler<GetAdminSectorsQuery, ApiResponse<IReadOnlyList<AdminSectorDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<AdminSectorDto>>> Handle(GetAdminSectorsQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<AdminSectorDto>>.Success(await stocks.GetSectorsAsync(cancellationToken), Messages.Done);
}
