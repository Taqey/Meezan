namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Assistant;

internal sealed class OwnedRow
{
    public string AssetClass { get; init; } = string.Empty;
    public decimal Amount { get; init; }
}
