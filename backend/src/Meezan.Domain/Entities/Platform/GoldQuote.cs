namespace Meezan.Domain.Entities.Platform;

public sealed class GoldQuote
{
    public byte Karat { get; set; }

    /// <summary>What a shop asks for, without workmanship.</summary>
    public decimal PricePerGram { get; set; }

    /// <summary>What a shop pays. Null when only one price is known.</summary>
    public decimal? BuyPerGram { get; set; }

    /// <summary>The moment the source gives. Null for a price typed by hand.</summary>
    public DateTime? PricedAt { get; set; }
    public DateOnly PricedOn { get; set; }
    public required string Source { get; set; }
    public DateTime UpdatedAt { get; set; }
}
