using Meezan.Domain.Services.Income;

namespace Meezan.Domain.Services.MoneyFacts;

/// <summary>What is stored about one user's money, with nothing worked out yet. The dated lists may reach before the current period.</summary>
/// <param name="CarriedIn">Left from the month before and kept in hand.</param>
/// <param name="PlanDone">The investing questions are all answered.</param>
public sealed record MoneyFacts(
    DateOnly Today,
    DateOnly SetupDay,
    IReadOnlyList<IncomeFact> Income,
    DateOnly? SalaryArrivedOn = null,
    decimal? PlannedEssentials = null,
    bool CommitmentsDone = false,
    bool SavingsDone = false,
    int Dependants = 0,
    bool? HasSecondIncome = null,
    bool PlanDone = false,
    PeriodStartPayment? LastStart = null,
    decimal CarriedIn = 0)
{
    public IReadOnlyList<PaymentFact> Payments { get; init; } = [];
    public IReadOnlyList<SpentDayFact> Spending { get; init; } = [];
    public IReadOnlyList<MovementFact> Movements { get; init; } = [];
    public IReadOnlyList<InstalmentFact> Instalments { get; init; } = [];
    public IReadOnlyList<CommitmentFact> Commitments { get; init; } = [];
    public IReadOnlyList<SavingsFact> Savings { get; init; } = [];
}
