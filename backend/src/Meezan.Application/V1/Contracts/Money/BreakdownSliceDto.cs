namespace Meezan.Application.V1.Contracts.Money;

public sealed record BreakdownSliceDto(
    int CategoryId,
    decimal Total,
    bool HasChildren);
