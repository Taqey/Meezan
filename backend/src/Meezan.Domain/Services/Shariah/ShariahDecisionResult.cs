using Meezan.Domain.Enums.Shariah;

namespace Meezan.Domain.Services.Shariah;

/// <param name="DecidedBy">Who said compliant, sources before standards.</param>
public sealed record ShariahDecisionResult(ShariahState State, IReadOnlyList<string> DecidedBy);
