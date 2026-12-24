namespace Meezan.Application.Features.DataSources.Common.Models;

/// <param name="TradedAt">When the source says the value was reached, UTC; null when it does not say.</param>
public sealed record SourceIndexValue(string Code, decimal Value, decimal? ChangePct, string Source, DateTime? TradedAt = null);
