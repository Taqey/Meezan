namespace Meezan.Application.Features.Assistant.Queries.GetDecisions;

public sealed record SavedDecisionDto(
    long Id,
    string Tool,
    IReadOnlyDictionary<string, decimal> Inputs,
    DateTime SavedAt);
