using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Entities.Money;

/// <summary>One row per kind. The kind is known at sign-up, the amount only after the first money question.</summary>
public sealed class IncomeSource
{
    private IncomeSource() { }

    public long Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public IncomeKind Kind { get; private set; }
    public decimal? UsualAmount { get; private set; }
    public byte? FromDay { get; private set; }
    public byte? ToDay { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public byte[] RowVersion { get; private set; } = [];

    public static IncomeSource Create(string userId, IncomeKind kind, DateTime now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        return new IncomeSource { UserId = userId, Kind = kind, UpdatedAt = now };
    }

    public void SetUsualAmount(decimal? amount, DateTime now)
    {
        if (amount is { } value) ArgumentOutOfRangeException.ThrowIfNegative(value, nameof(amount));
        (UsualAmount, UpdatedAt) = (amount, now);
    }

    /// <summary>The days a salary usually arrives. The range may cross the end of the month (28 to 3).</summary>
    public void SetPayday(int fromDay, int toDay, DateTime now)
    {
        if (Kind != IncomeKind.Salary) throw new InvalidOperationException("Only a salary has a payday range.");
        ArgumentOutOfRangeException.ThrowIfLessThan(fromDay, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(fromDay, 31);
        ArgumentOutOfRangeException.ThrowIfLessThan(toDay, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(toDay, 31);
        (FromDay, ToDay, UpdatedAt) = ((byte)fromDay, (byte)toDay, now);
    }
}
