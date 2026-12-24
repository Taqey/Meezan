namespace Meezan.Application.Features.Stocks.Common.Dtos;

public sealed record FacetDto(
    string Key,
    int Count,
    string? Name = null);
