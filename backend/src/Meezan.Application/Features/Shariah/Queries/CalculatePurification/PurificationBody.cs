using Meezan.Domain.Enums.Shariah;

namespace Meezan.Application.Features.Shariah.Queries.CalculatePurification;

public sealed record PurificationBody(
    string Ticker,
    PurificationMethod Method,
    int? Shares = null,
    decimal? Dividends = null,
    decimal? CapitalGain = null,
    int? DaysHeld = null);
