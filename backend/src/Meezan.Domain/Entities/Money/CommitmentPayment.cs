using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Entities.Money;

/// <summary>A movement on one commitment. It keeps what the commitment looked like before, so it can be undone.</summary>
public sealed class CommitmentPayment
{
    private CommitmentPayment() { }

    public long Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public long CommitmentId { get; private set; }
    public Commitment? Commitment { get; private set; }
    public CommitmentPaymentKind Kind { get; private set; }
    public decimal Amount { get; private set; }

    /// <summary>The day it happened; decides which month it belongs to.</summary>
    public DateOnly PaidOn { get; private set; }

    /// <summary>The due date it covered.</summary>
    public DateOnly DueOn { get; private set; }
    public decimal ReservedBefore { get; private set; }
    public DateOnly ReservedFromBefore { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public static CommitmentPayment Create(Commitment commitment, CommitmentPaymentKind kind, decimal amount, DateOnly paidOn, DateTime now)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        return new CommitmentPayment
        {
            UserId = commitment.UserId,
            Commitment = commitment,
            Kind = kind,
            Amount = amount,
            PaidOn = paidOn,
            DueOn = commitment.NextDue,
            ReservedBefore = commitment.AlreadyReserved,
            ReservedFromBefore = commitment.ReservedFrom,
            CreatedAt = now
        };
    }
}
