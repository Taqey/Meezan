using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Search;
using Meezan.Application.Common.Results;

namespace Meezan.Application.Features.Search.Queries.GlobalSearch;

public sealed record GlobalSearchQuery(string? Term) : IRequest<Result<PublicSearchResultDto>>;

public sealed class GlobalSearchQueryHandler : IRequestHandler<GlobalSearchQuery, Result<PublicSearchResultDto>>
{
    private readonly IPublicSearchReadQuery _searchReadQuery;

    public GlobalSearchQueryHandler(IPublicSearchReadQuery searchReadQuery)
    {
        _searchReadQuery = searchReadQuery;
    }

    public async Task<Result<PublicSearchResultDto>> Handle(GlobalSearchQuery request, CancellationToken cancellationToken)
    {
        var term = request.Term?.Trim();
        if (string.IsNullOrWhiteSpace(term))
        {
            return Result.Success(new PublicSearchResultDto(
                Array.Empty<PublicSearchFundItemDto>(),
                Array.Empty<PublicSearchStockItemDto>(),
                Array.Empty<PublicSearchIndexItemDto>()));
        }

        var result = await _searchReadQuery.SearchAsync(term, cancellationToken);
        return Result.Success(result);
    }
}
