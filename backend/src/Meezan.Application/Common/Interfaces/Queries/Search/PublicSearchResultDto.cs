namespace Meezan.Application.Common.Interfaces.Queries.Search;

public sealed record PublicSearchResultDto(
    IReadOnlyList<PublicSearchFundItemDto> Funds,
    IReadOnlyList<PublicSearchStockItemDto> Stocks,
    IReadOnlyList<PublicSearchIndexItemDto> Indices);
