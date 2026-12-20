using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Funds.Listing.Dtos;

namespace Meezan.Application.Features.Funds.Listing.Queries.GetFundStats;

public sealed class GetFundStatsQueryHandler : IRequestHandler<GetFundStatsQuery, ApiResponse<FundStatsDto>>
{
    private readonly IFundReadQuery _readQuery;

    public GetFundStatsQueryHandler(IFundReadQuery readQuery)
    {
        _readQuery = readQuery;
    }

    public async Task<ApiResponse<FundStatsDto>> Handle(GetFundStatsQuery request, CancellationToken cancellationToken)
        => ApiResponse<FundStatsDto>.Success(await _readQuery.GetStatsAsync(cancellationToken));
}
