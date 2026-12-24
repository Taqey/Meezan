using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Savings;

public sealed record EmergencyFundInput(
    IReadOnlyCollection<IncomeKind> IncomeKinds,
    int Dependants,
    bool? HasSecondIncome,
    decimal Essentials,
    decimal MonthlyReserve,
    decimal UsualIncome,
    decimal Saved);
