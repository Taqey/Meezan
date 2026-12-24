using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Entities.Money;

/// <summary>Money that arrived.</summary>
public sealed class Payment
{
    private Payment() { }

    public long Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;

    /// <summary>Made on the phone, so a retry never records the same money twice.</summary>
    public string ClientId { get; private set; } = string.Empty;
    public PaymentKind Kind { get; private set; }
    public decimal Amount { get; private set; }
    public DateOnly ReceivedOn { get; private set; }
    public bool StartsPeriod { get; private set; }
    public PaymentDestination Destination { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public static Payment Create(string userId, string clientId, PaymentKind kind, decimal amount, DateOnly receivedOn, bool startsPeriod, PaymentDestination destination, DateTime now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentException.ThrowIfNullOrWhiteSpace(clientId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        return new Payment
        {
            UserId = userId,
            ClientId = clientId,
            Kind = kind,
            Amount = amount,
            ReceivedOn = receivedOn,
            StartsPeriod = startsPeriod,
            Destination = destination,
            CreatedAt = now
        };
    }
}
