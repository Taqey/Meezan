namespace Meezan.Infrastructure.DataSources.Indices.Values;

/// <summary>The last value of an index over the socket.</summary>
public sealed record IndexSocketValue(
    decimal? Value,
    decimal? Change,
    decimal? ChangePct,
    bool IsUp,
    string? SourceDateText,
    DateTime? TradedAt = null);
