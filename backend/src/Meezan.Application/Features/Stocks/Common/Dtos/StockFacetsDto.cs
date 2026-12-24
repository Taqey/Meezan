namespace Meezan.Application.Features.Stocks.Common.Dtos;

public sealed record StockFacetsDto(
    int Shariah,
    IReadOnlyList<FacetDto> Size,
    IReadOnlyList<FacetDto> Fair,
    IReadOnlyList<FacetDto> Profit,
    IReadOnlyList<FacetDto> Index,
    IReadOnlyList<FacetDto> Sector,
    int WithoutFairValue,
    int WithoutPe,
    int WithoutSize,
    int WithoutProfit);
