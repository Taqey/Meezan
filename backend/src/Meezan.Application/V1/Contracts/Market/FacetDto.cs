namespace Meezan.Application.V1.Contracts.Market;

public sealed record FacetDto(
    string Key,
    int Count,
    string? Name = null);
