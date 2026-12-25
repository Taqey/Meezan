namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Assistant;

internal sealed class AssumptionRow
{
    public string Key { get; init; } = string.Empty;
    public decimal Value { get; init; }
    public DateOnly AsOf { get; init; }
}
