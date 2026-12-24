using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Savings;

/// <param name="Percent">Of the income, after every fact.</param>
/// <param name="Planned">For the whole month, moved or not.</param>
/// <param name="Due">Planned and not moved yet.</param>
/// <param name="ForDebt">The half that goes to a costly debt instead.</param>
public sealed record EmergencyTransferResult(decimal Percent, decimal Planned, decimal Due, decimal ForDebt, IReadOnlyList<EmergencyFact> Facts);
