using Meezan.Domain.Money;

namespace Meezan.Infrastructure.ReadServicesV1.Assistant;

internal sealed class OwnedRow
{
    public string AssetClass { get; init; } = string.Empty;
    public decimal Amount { get; init; }
}
