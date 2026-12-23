namespace Meezan.Application.V1.Contracts.Market;

public sealed record SaveDecisionBody(
    string Tool,
    IReadOnlyDictionary<string, decimal> Inputs);
