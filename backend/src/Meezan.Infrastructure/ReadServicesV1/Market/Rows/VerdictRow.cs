using Meezan.Domain.Market;

namespace Meezan.Infrastructure.ReadServicesV1.Market.Rows;

internal sealed class VerdictRow
{
    public string Ticker { get; init; } = string.Empty;
    public ShariahState? State { get; init; }
    public string? DecidedBy { get; init; }
    public bool? ActivityOk { get; init; }
    public bool? HasBoard { get; init; }
    public decimal? ProhibitedIncomePct { get; init; }
    public decimal? InterestDebtPct { get; init; }
}
