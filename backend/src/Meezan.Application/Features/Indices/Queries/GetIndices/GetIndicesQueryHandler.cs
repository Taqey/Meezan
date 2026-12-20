using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Indices;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Indices.DTOs;

namespace Meezan.Application.Features.Indices.Queries.GetIndices;

public class GetIndicesQueryHandler : IRequestHandler<GetIndicesQuery, ApiResponse<List<IndexSummaryDto>>>
{
    private readonly IIndexRepository _indexRepo;

    public GetIndicesQueryHandler(IIndexRepository indexRepo)
    {
        _indexRepo = indexRepo;
    }

    public async Task<ApiResponse<List<IndexSummaryDto>>> Handle(GetIndicesQuery request, CancellationToken cancellationToken)
    {
        var summaries = await _indexRepo.GetAllSummariesAsync(cancellationToken);
        var items = summaries
            .Where(s => !string.Equals(s.Code, "Sectoral-Indices", StringComparison.OrdinalIgnoreCase))
            .Select(s => new IndexSummaryDto(
                s.Code,
                s.NameAr,
                s.NameEn,
                s.Description,
                s.ConstituentsCount,
                s.LastUpdated
            ))
            .ToList();
        return ApiResponse<List<IndexSummaryDto>>.Success(items);
    }
}
