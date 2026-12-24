namespace Meezan.Domain.Entities.Money;

/// <summary>What the user answered in the basics. A null date or amount means the question is still open.</summary>
public sealed class MoneySetup
{
    private MoneySetup() { }

    public string UserId { get; private set; } = string.Empty;

    /// <summary>The month starts here until money is recorded.</summary>
    public DateOnly SetupOn { get; private set; }
    /// <summary>What the user said they spend on essentials, without instalments. Null until they answer.</summary>
    public decimal? PlannedEssentials { get; private set; }

    /// <summary>They saw what is really spent and kept their number, so they are not asked again until they change it.</summary>
    public bool EssentialsKept { get; private set; }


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
        (PlannedEssentials, EssentialsKept, UpdatedAt) = (amount, false, now);
    }

    public void KeepEssentials(DateTime now) => (EssentialsKept, UpdatedAt) = (true, now);
}
