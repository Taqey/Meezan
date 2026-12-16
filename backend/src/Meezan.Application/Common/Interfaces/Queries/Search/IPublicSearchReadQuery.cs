namespace Meezan.Application.Common.Interfaces.Queries.Search;

public sealed record PublicSearchFundItemDto(int Id, string Slug, string NameAr, string NameEn, decimal? Return1Y, bool IsIslamic);
public sealed record PublicSearchStockItemDto(int Id, string Ticker, string? NameAr, string? NameEn);
public sealed record PublicSearchIndexItemDto(int Id, string Code, string? NameAr, string? NameEn);

public sealed record PublicSearchResultDto(
    IReadOnlyList<PublicSearchFundItemDto> Funds,
    IReadOnlyList<PublicSearchStockItemDto> Stocks,
    IReadOnlyList<PublicSearchIndexItemDto> Indices);

public interface IPublicSearchReadQuery
{
    Task<PublicSearchResultDto> SearchAsync(string term, CancellationToken ct = default);
}
