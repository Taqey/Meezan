using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Search;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Search.Queries.GlobalSearch;

public sealed class GlobalSearchQueryHandler : IRequestHandler<GlobalSearchQuery, ApiResponse<PublicSearchResultDto>>
{
    private readonly IPublicSearchReadQuery _searchReadQuery;

    public GlobalSearchQueryHandler(IPublicSearchReadQuery searchReadQuery)
    {
        _searchReadQuery = searchReadQuery;
    }

    public async Task<ApiResponse<PublicSearchResultDto>> Handle(GlobalSearchQuery request, CancellationToken cancellationToken)
    {
        var term = request.Term?.Trim();
        if (string.IsNullOrWhiteSpace(term))
        {
            return ApiResponse<PublicSearchResultDto>.Success(new PublicSearchResultDto(
                Array.Empty<PublicSearchFundItemDto>(),
                Array.Empty<PublicSearchStockItemDto>(),
                Array.Empty<PublicSearchIndexItemDto>()));
        }

        var result = await _searchReadQuery.SearchAsync(term, cancellationToken);
        return ApiResponse<PublicSearchResultDto>.Success(result);
    }
}
