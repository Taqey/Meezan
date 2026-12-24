using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Entities.Money;

/// <summary>A month of the user's money, from one income to the next. <see cref="EndOn"/> is exclusive; null means it is still running.</summary>
public sealed class Period
{
    private Period() { }

    public long Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public DateOnly StartOn { get; private set; }
    public DateOnly? EndOn { get; private set; }
    public PeriodStart StartedBy { get; private set; }

    /// <summary>Left from the month before and kept in hand.</summary>
    public decimal CarriedIn { get; private set; }
    public LeftoverDestination? LeftoverTo { get; private set; }
    public decimal? LeftoverAmount { get; private set; }
    public DateTime? ClosedAt { get; private set; }
    public byte[] RowVersion { get; private set; } = [];

    public static Period Start(string userId, DateOnly startOn, PeriodStart startedBy, decimal carriedIn = 0)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        return new Period { UserId = userId, StartOn = startOn, StartedBy = startedBy, CarriedIn = carriedIn };
    }

    public void End(DateOnly endOn)
    {
        if (endOn <= StartOn) throw new ArgumentOutOfRangeException(nameof(endOn), "A period ends after it starts.");
        EndOn = endOn;
    }

    /// <summary>Undo of the payment that ended this period.</summary>
    public void Reopen() => (EndOn, LeftoverTo, LeftoverAmount, ClosedAt) = (null, null, null, null);

    public void SettleLeftover(LeftoverDestination destination, decimal amount, DateTime now) =>
        (LeftoverTo, LeftoverAmount, ClosedAt) = (destination, amount, now);
}
