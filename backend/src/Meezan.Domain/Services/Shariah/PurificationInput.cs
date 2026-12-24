using Meezan.Domain.Enums.Shariah;

namespace Meezan.Domain.Services.Shariah;

/// <param name="Rate">Percent of income to purify, from the method's own source.</param>
/// <param name="ProhibitedPerShare">Yearly prohibited income of one share.</param>
public sealed record PurificationInput(
    PurificationMethod Method,
    decimal? Rate = null,
    decimal? Dividends = null,
    decimal? CapitalGain = null,
    int? Shares = null,
    int? DaysHeld = null,
    decimal? ProhibitedPerShare = null);
