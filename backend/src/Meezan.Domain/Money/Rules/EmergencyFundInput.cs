namespace Meezan.Domain.Money.Rules;

/// <param name="Surplus">Surplus of the usual month.</param>
public sealed record EmergencyFundInput(
    IReadOnlyCollection<IncomeKind> IncomeKinds,
    int Dependants,
    bool? HasSecondIncome,
    decimal Essentials,
    decimal MonthlyReserve,
    decimal Saved,
    decimal Surplus);
