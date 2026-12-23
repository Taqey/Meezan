using Meezan.Domain.Market;

namespace Meezan.Infrastructure.ReadServicesV1.Market.Rows;

internal sealed class OpinionRow
{
    public string Source { get; init; } = string.Empty;
    public OpinionState State { get; init; }
    public string? Note { get; init; }
}
