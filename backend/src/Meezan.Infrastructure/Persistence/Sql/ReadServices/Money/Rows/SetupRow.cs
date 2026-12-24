namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Money.Rows;

internal sealed class SetupRow
{
    public DateOnly? SetupOn { get; init; }
    public DateOnly? SalaryArrivedOn { get; init; }
    public decimal? PlannedEssentials { get; init; }
    public bool CommitmentsDone { get; init; }
    public bool SavingsDone { get; init; }
    public int Dependants { get; init; }
    public bool? HasSecondIncome { get; init; }
    public bool PlanDone { get; init; }
    public Meezan.Domain.Enums.Money.PaymentKind? LastStartKind { get; init; }
    public DateOnly? LastStartOn { get; init; }
    public decimal CarriedIn { get; init; }
}
