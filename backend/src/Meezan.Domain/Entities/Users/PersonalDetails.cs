using Meezan.Domain.Enums.Users;

namespace Meezan.Domain.Entities.Users;

/// <summary>Who the user is. One row per account; no money here.</summary>
public sealed class PersonalDetails
{
    private PersonalDetails() { }

    public string UserId { get; private set; } = string.Empty;
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public short BirthYear { get; private set; }
    public Gender Gender { get; private set; }
    public byte Dependants { get; private set; }
    public bool? HasSecondIncome { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public static PersonalDetails Create(string userId, string firstName, string lastName, int birthYear, Gender gender, int dependants, bool? hasSecondIncome, DateTime now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        var details = new PersonalDetails { UserId = userId };
        details.Update(firstName, lastName, birthYear, gender, dependants, hasSecondIncome, now);
        return details;
    }

    public void Update(string firstName, string lastName, int birthYear, Gender gender, int dependants, bool? hasSecondIncome, DateTime now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
        ArgumentException.ThrowIfNullOrWhiteSpace(lastName);
        ArgumentOutOfRangeException.ThrowIfLessThan(birthYear, 1900);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(birthYear, now.Year);
        ArgumentOutOfRangeException.ThrowIfNegative(dependants);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(dependants, 30);
        (FirstName, LastName, BirthYear, Gender) = (firstName.Trim(), lastName.Trim(), (short)birthYear, gender);
        (Dependants, HasSecondIncome, UpdatedAt) = ((byte)dependants, hasSecondIncome, now);
    }
}
