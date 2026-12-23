namespace Meezan.Domain.Market.Rules;

/// <param name="DecidedBy">Who said compliant, sources before standards.</param>
public sealed record ShariahDecisionResult(ShariahState State, IReadOnlyList<string> DecidedBy);
