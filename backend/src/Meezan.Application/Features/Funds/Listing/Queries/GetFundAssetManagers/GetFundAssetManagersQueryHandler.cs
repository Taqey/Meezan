using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Funds.Listing.Dtos;

namespace Meezan.Application.Features.Funds.Listing.Queries.GetFundAssetManagers;

public sealed class GetFundAssetManagersQueryHandler : IRequestHandler<GetFundAssetManagersQuery, ApiResponse<List<FundAssetManagerOptionDto>>>
{
    private readonly IFundReadQuery _readQuery;

    public GetFundAssetManagersQueryHandler(IFundReadQuery readQuery)
    {
        _readQuery = readQuery;
    }

    public async Task<ApiResponse<List<FundAssetManagerOptionDto>>> Handle(GetFundAssetManagersQuery request, CancellationToken cancellationToken)
        => ApiResponse<List<FundAssetManagerOptionDto>>.Success(await _readQuery.GetAssetManagersAsync(cancellationToken));
}
