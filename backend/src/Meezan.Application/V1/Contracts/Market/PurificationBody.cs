using Meezan.Domain.Market.Rules;

namespace Meezan.Application.V1.Contracts.Market;

public sealed record PurificationBody(
    string Ticker,
    PurificationMethod Method,
    int? Shares = null,
    decimal? Dividends = null,
    decimal? CapitalGain = null,
    int? DaysHeld = null);
