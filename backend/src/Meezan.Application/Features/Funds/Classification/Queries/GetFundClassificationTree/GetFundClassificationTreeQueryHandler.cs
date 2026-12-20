using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Funds.Classification.Dtos;

namespace Meezan.Application.Features.Funds.Classification.Queries.GetFundClassificationTree;

public sealed class GetFundClassificationTreeQueryHandler : IRequestHandler<GetFundClassificationTreeQuery, ApiResponse<List<FundClassificationTreeDto>>>
{
    private readonly IFundReadQuery _readQuery;

    public GetFundClassificationTreeQueryHandler(IFundReadQuery readQuery)
    {
        _readQuery = readQuery;
    }

    public async Task<ApiResponse<List<FundClassificationTreeDto>>> Handle(GetFundClassificationTreeQuery request, CancellationToken cancellationToken)
    {
        return ApiResponse<List<FundClassificationTreeDto>>.Success(await _readQuery.GetClassificationTreeAsync(cancellationToken));
    }
}
