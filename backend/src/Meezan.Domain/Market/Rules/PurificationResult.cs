namespace Meezan.Domain.Market.Rules;

/// <param name="Missing">Numbers that are needed and unknown; the amount stays 0 then.</param>
public sealed record PurificationResult(decimal Amount, IReadOnlyList<string> Missing);
