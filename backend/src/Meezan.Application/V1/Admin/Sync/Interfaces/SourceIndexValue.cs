namespace Meezan.Application.V1.Admin.Sync.Interfaces;

/// <param name="TradedAt">When the source says the value was reached, UTC; null when it does not say.</param>
public sealed record SourceIndexValue(string Code, decimal Value, decimal? ChangePct, string Source, DateTime? TradedAt = null);
