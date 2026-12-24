namespace Meezan.Application.Features.Stocks.Common.Dtos;

public sealed record StockQuery(
    string? Q = null,
    bool? Shariah = null,
    IReadOnlyList<int>? SectorId = null,
    string? Index = null,
    IReadOnlyList<SizeBand>? Size = null,
    FairFilter? Fair = null,
    ProfitFilter? Profit = null,
    StockSort? Sort = null,
    int? Page = null,
    int? PageSize = null);
