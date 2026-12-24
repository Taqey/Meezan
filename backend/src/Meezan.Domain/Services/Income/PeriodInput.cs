using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Income;

/// <param name="SalaryArrived">The answer given at setup inside the payday window; null when it was not asked.</param>
public sealed record PeriodInput(
    DateOnly Today,
    DateOnly SetupDay,
    IReadOnlyCollection<IncomeKind> IncomeKinds,
    int? SalaryFromDay = null,
    bool? SalaryArrived = null,
    PeriodStartPayment? LastStart = null);
