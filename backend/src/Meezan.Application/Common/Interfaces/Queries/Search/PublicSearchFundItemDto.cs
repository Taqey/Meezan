namespace Meezan.Application.Common.Interfaces.Queries.Search;

public sealed record PublicSearchFundItemDto(int Id, string Slug, string NameAr, string NameEn, decimal? Return1Y, bool IsIslamic);
