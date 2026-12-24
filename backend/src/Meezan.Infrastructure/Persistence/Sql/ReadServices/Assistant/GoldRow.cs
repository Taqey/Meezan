namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Assistant;

internal sealed class GoldRow
{
    public int Karat { get; init; }
    public decimal PricePerGram { get; init; }
    public DateOnly PricedOn { get; init; }
    public string Source { get; init; } = string.Empty;
}
