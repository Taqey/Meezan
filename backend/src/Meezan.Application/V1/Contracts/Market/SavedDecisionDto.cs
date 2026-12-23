namespace Meezan.Application.V1.Contracts.Market;

public sealed record SavedDecisionDto(
    long Id,
    string Tool,
    IReadOnlyDictionary<string, decimal> Inputs,
    DateTime SavedAt);
