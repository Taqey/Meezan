namespace Meezan.Application.Features.Assistant.Commands.SaveDecision;

public sealed record SaveDecisionBody(
    string Tool,
    IReadOnlyDictionary<string, decimal> Inputs);
