using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Income;

public sealed record PeriodInput(
    DateOnly Today,
    DateOnly SetupDay,
    IReadOnlyCollection<IncomeKind> IncomeKinds,
    PeriodStartPayment? LastStart = null);
