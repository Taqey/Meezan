using Meezan.Domain.Primitives;

namespace Meezan.Domain.ValueObjects;

public sealed class MoneyAmount : ValueObject
{
    public decimal Amount { get; }
    public string Currency { get; }

    private MoneyAmount(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static MoneyAmount Create(decimal amount, string currency = "EGP")
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Money amount cannot be negative.");
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new ArgumentException("Currency code is required.", nameof(currency));
        }

        return new MoneyAmount(decimal.Round(amount, 4, MidpointRounding.AwayFromZero), currency.Trim().ToUpperInvariant());
    }

    public MoneyAmount Add(MoneyAmount other)
    {
        if (!string.Equals(Currency, other.Currency, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"Cannot add {Currency} and {other.Currency}.");
        }

        return new MoneyAmount(Amount + other.Amount, Currency);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }

    public override string ToString() => $"{Amount:N2} {Currency}";
}
