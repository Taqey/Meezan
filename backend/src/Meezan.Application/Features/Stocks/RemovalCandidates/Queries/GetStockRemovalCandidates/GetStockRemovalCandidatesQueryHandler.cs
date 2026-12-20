using MediatR;
using Meezan.Application.Common.Interfaces.Queries.RemovalCandidates;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Stocks.RemovalCandidates.DTOs;

namespace Meezan.Application.Features.Stocks.RemovalCandidates.Queries.GetStockRemovalCandidates;

public sealed class GetStockRemovalCandidatesQueryHandler : IRequestHandler<GetStockRemovalCandidatesQuery, ApiResponse<List<RemovalCandidateDto>>>
{
    private readonly IRemovalCandidatesReadQuery _readQuery;

    public GetStockRemovalCandidatesQueryHandler(IRemovalCandidatesReadQuery readQuery)
    {
        _readQuery = readQuery;
    }

    public async Task<ApiResponse<List<RemovalCandidateDto>>> Handle(GetStockRemovalCandidatesQuery request, CancellationToken cancellationToken)
    {
        var items = await _readQuery.GetRemovalCandidatesAsync(cancellationToken);
        return ApiResponse<List<RemovalCandidateDto>>.Success(items);
    }
}
