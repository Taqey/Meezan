using Meezan.Domain.Primitives;

namespace Meezan.Domain.ValueObjects;

public sealed class TickerSymbol : ValueObject
{
    public const int MaxLength = 24;

    public string Value { get; }

    private TickerSymbol(string value)
    {
        Value = value;
    }

    public static TickerSymbol Create(string rawTicker)
    {
        if (string.IsNullOrWhiteSpace(rawTicker))
        {
            throw new ArgumentException("Ticker symbol cannot be empty.", nameof(rawTicker));
        }

        var normalized = rawTicker.Trim().ToUpperInvariant();
        if (normalized.Length > MaxLength)
        {
            throw new ArgumentException($"Ticker symbol cannot exceed {MaxLength} characters.", nameof(rawTicker));
        }

        return new TickerSymbol(normalized);
    }

    public static bool TryCreate(string? rawTicker, out TickerSymbol? symbol)
    {
        if (string.IsNullOrWhiteSpace(rawTicker))
        {
            symbol = null;
            return false;
        }

        var normalized = rawTicker.Trim().ToUpperInvariant();
        if (normalized.Length > MaxLength)
        {
            symbol = null;
            return false;
        }

        symbol = new TickerSymbol(normalized);
        return true;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;

    public static implicit operator string(TickerSymbol symbol) => symbol.Value;
}
