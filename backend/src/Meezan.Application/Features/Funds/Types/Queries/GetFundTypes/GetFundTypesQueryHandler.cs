using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Funds.Types.Dtos;

namespace Meezan.Application.Features.Funds.Types.Queries.GetFundTypes;

public sealed class GetFundTypesQueryHandler : IRequestHandler<GetFundTypesQuery, ApiResponse<List<FundTypeOptionDto>>>
{
    private readonly IFundReadQuery _readQuery;

    public GetFundTypesQueryHandler(IFundReadQuery readQuery)
    {
        _readQuery = readQuery;
    }

    public async Task<ApiResponse<List<FundTypeOptionDto>>> Handle(GetFundTypesQuery request, CancellationToken cancellationToken)
        => ApiResponse<List<FundTypeOptionDto>>.Success(await _readQuery.GetTypeOptionsAsync(cancellationToken));
}
