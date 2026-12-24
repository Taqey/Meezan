namespace Meezan.Domain.Entities.Money;

/// <summary>The emergency fund's own balance, outside savings and investing. One per user, made on the first use.</summary>
public sealed class EmergencyAccount
{
    private EmergencyAccount() { }

    public string UserId { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public byte[] RowVersion { get; private set; } = [];

    public static EmergencyAccount Create(string userId, DateTime now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        return new EmergencyAccount { UserId = userId, UpdatedAt = now };
    }

    /// <summary>What the user says is in it.</summary>
    public void Set(decimal amount, DateTime now)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        (Amount, UpdatedAt) = (amount, now);
    }

    /// <summary>Adds when positive, takes when negative. It never goes below zero.</summary>
    public void Change(decimal amount, DateTime now)
    {
        if (Amount + amount < 0) throw new InvalidOperationException("The emergency fund does not cover this amount.");
        (Amount, UpdatedAt) = (Amount + amount, now);
    }
}
