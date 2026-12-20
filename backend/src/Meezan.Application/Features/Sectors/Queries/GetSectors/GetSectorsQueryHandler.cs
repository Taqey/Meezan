using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Stocks;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Sectors.DTOs;

namespace Meezan.Application.Features.Sectors.Queries.GetSectors;

public class GetSectorsQueryHandler
    : IRequestHandler<GetSectorsQuery, ApiResponse<List<SectorSummaryDto>>>
{
    private readonly IStockRepository _stockRepo;

    public GetSectorsQueryHandler(IStockRepository stockRepo)
    {
        _stockRepo = stockRepo;
    }

    public async Task<ApiResponse<List<SectorSummaryDto>>> Handle(
        GetSectorsQuery request,
        CancellationToken cancellationToken)
    {
        var sectors = await _stockRepo.GetSectorsWithCountAsync(cancellationToken);
        return ApiResponse<List<SectorSummaryDto>>.Success(sectors);
    }
}
