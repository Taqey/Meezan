namespace Meezan.Domain.Entities.Platform;

public sealed class GoldQuote
{
    public byte Karat { get; set; }
    public decimal PricePerGram { get; set; }
    public DateOnly PricedOn { get; set; }
    public required string Source { get; set; }
    public DateTime UpdatedAt { get; set; }
}
