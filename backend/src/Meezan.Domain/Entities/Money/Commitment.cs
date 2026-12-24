using Meezan.Domain.Enums.Money;
using Meezan.Domain.ValueObjects;

namespace Meezan.Domain.Entities.Money;

/// <summary>An instalment, a gam'eya or a dated expense. Removed ones stay as rows because their payments belong to past months.</summary>
public sealed class Commitment
{
    private Commitment() { }

    public long Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public CommitmentType Type { get; private set; }
    public string? Name { get; private set; }
    public decimal Amount { get; private set; }

    /// <summary>Zero means it is paid once.</summary>
    public byte EveryMonths { get; private set; }
    public DateOnly NextDue { get; private set; }
    public bool DueDayKnown { get; private set; }
    public short? PaymentsLeft { get; private set; }
    public short? PaymentsTotal { get; private set; }
    public decimal? YearlyRatePct { get; private set; }
    public decimal? CashPrice { get; private set; }
    public decimal AlreadyReserved { get; private set; }

    /// <summary>First month <see cref="AlreadyReserved"/> counts from: each later month adds its reserve.</summary>
    public DateOnly ReservedFrom { get; private set; }
    public DateOnly? GameyaStartMonth { get; private set; }
    public decimal? GameyaPayout { get; private set; }
    public DateOnly? GameyaPayoutMonth { get; private set; }
    public DateOnly? PayoutReceivedOn { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? RemovedAt { get; private set; }
    public byte[] RowVersion { get; private set; } = [];

    public bool IsFinished => PaymentsLeft == 0;

    public static Commitment Create(string userId, CommitmentTerms terms, DateOnly today, DateTime now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        var commitment = new Commitment { UserId = userId, CreatedAt = now };
        commitment.Edit(terms, today);
        return commitment;
    }

    public void Edit(CommitmentTerms terms, DateOnly today)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(terms.Amount);
        ArgumentOutOfRangeException.ThrowIfNegative(terms.EveryMonths);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(terms.EveryMonths, 60);
        // A subtraction can give a decimal zero with a minus sign, which ThrowIfNegative refuses.
        ArgumentOutOfRangeException.ThrowIfLessThan(terms.AlreadyReserved, 0);
        if (terms.PaymentsLeft is { } left) ArgumentOutOfRangeException.ThrowIfNegative(left);
        if (terms.PaymentsLeft > terms.PaymentsTotal) throw new ArgumentException("Payments left cannot pass the total.", nameof(terms));
        if ((terms.Type == CommitmentType.Gameya) != (terms.Gameya is not null)) throw new ArgumentException("Gam'eya terms belong to a gam'eya, and it needs them.", nameof(terms));

        (Type, Name, Amount) = (terms.Type, string.IsNullOrWhiteSpace(terms.Name) ? null : terms.Name.Trim(), terms.Amount);
        (EveryMonths, NextDue, DueDayKnown) = ((byte)terms.EveryMonths, terms.NextDue, terms.DueDayKnown);
        PaymentsLeft = (short?)terms.PaymentsLeft ?? (terms.EveryMonths == 0 ? (short)(IsFinished ? 0 : 1) : null);
        PaymentsTotal = (short?)terms.PaymentsTotal;
        (YearlyRatePct, CashPrice) = (terms.YearlyRatePct, terms.CashPrice);
        (AlreadyReserved, ReservedFrom) = (terms.AlreadyReserved, today);
        (GameyaStartMonth, GameyaPayout, GameyaPayoutMonth) = (terms.Gameya?.StartMonth, terms.Gameya?.Payout, terms.Gameya?.PayoutMonth);
    }

    /// <summary>Moves to the next due date after a payment. The caller computes the date; what was set aside is spent.</summary>
    public void MarkPaid(DateOnly nextDue, DateOnly today)
    {
        if (PaymentsLeft == 0) throw new InvalidOperationException("Nothing is left to pay.");
        (NextDue, AlreadyReserved, ReservedFrom) = (nextDue, 0, today);
        if (PaymentsLeft is { } left) PaymentsLeft = (short)(left - 1);
    }

    /// <summary>Undo of <see cref="MarkPaid"/>, from the values kept on the payment row.</summary>
    public void UndoPaid(CommitmentPayment payment)
    {
        (NextDue, AlreadyReserved, ReservedFrom) = (payment.DueOn, payment.ReservedBefore, payment.ReservedFromBefore);
        if (PaymentsLeft is { } left) PaymentsLeft = (short)(left + 1);
    }

    public void ReceivePayout(DateOnly day)
    {
        if (Type != CommitmentType.Gameya) throw new InvalidOperationException("Only a gam'eya has a payout.");
        if (PayoutReceivedOn is not null) throw new InvalidOperationException("The payout was already received.");
        PayoutReceivedOn = day;
    }

    public void UndoPayout() => PayoutReceivedOn = null;

    public void Remove(DateTime now) => RemovedAt ??= now;
}
