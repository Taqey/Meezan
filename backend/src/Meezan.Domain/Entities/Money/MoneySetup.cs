namespace Meezan.Domain.Entities.Money;

/// <summary>What the user answered in the basics. A null date or amount means the question is still open.</summary>
public sealed class MoneySetup
{
    private MoneySetup() { }

    public string UserId { get; private set; } = string.Empty;

    /// <summary>First period of users without a salary starts here.</summary>
    public DateOnly SetupOn { get; private set; }
    public DateOnly? SalaryArrivedOn { get; private set; }
    /// <summary>Only accounts moved from the old site have it. The app no longer asks.</summary>
    public decimal? PlannedEssentials { get; private set; }

    /// <summary>Not asked any more since 24 December 2026. Drop both columns with the next schema change.</summary>
    public bool CommitmentsDone { get; private set; }
    public bool SavingsDone { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public byte[] RowVersion { get; private set; } = [];

    public static MoneySetup Create(string userId, DateOnly setupOn, DateTime now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        return new MoneySetup { UserId = userId, SetupOn = setupOn, UpdatedAt = now };
    }

    public void PlanEssentials(decimal amount, DateTime now)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        (PlannedEssentials, UpdatedAt) = (amount, now);
    }

    public void SetSalaryArrived(DateOnly? day, DateTime now) => (SalaryArrivedOn, UpdatedAt) = (day, now);
}
