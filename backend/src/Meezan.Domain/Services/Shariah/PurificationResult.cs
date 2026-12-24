namespace Meezan.Domain.Services.Shariah;

/// <param name="Missing">Numbers that are needed and unknown; the amount stays 0 then.</param>
public sealed record PurificationResult(decimal Amount, IReadOnlyList<string> Missing);
