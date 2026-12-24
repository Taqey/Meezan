namespace Meezan.Application.Features.Expenses.Queries.GetBreakdown;

public sealed record BreakdownSliceDto(
    int CategoryId,
    decimal Total,
    bool HasChildren);
