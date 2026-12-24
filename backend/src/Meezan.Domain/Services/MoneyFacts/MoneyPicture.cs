using Meezan.Domain.Common;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.Services.Budget;
using Meezan.Domain.Services.Income;
using Meezan.Domain.Services.Savings;

namespace Meezan.Domain.Services.MoneyFacts;

/// <summary>Every number the app shows about the current month, worked out once from the stored facts.</summary>
public sealed class MoneyPicture
{
    private MoneyPicture(MoneyFacts facts)
    {
        Facts = facts;
        Period = MoneyPeriod.Resolve(new(facts.Today, facts.SetupDay, [.. facts.Income.Select(i => i.Kind)], facts.LastStart));
        Payments = [.. facts.Payments.Where(p => InPeriod(p.On))];
        Movements = [.. facts.Movements.Where(m => InPeriod(m.On))];
        Instalments = [.. facts.Instalments.Where(i => InPeriod(i.On))];
        Commitments = [.. facts.Commitments.Select(Picture)];

        UsualIncome = facts.Income.Sum(i => i.UsualAmount ?? 0);
        Income = PeriodIncome.Calculate(new([.. Payments.Select(p => new PeriodPayment(p.Kind, p.Amount, p.Destination))], facts.CarriedIn));
        EssentialsSpent = facts.Spending.Where(s => InPeriod(s.On)).Sum(s => s.Essentials);
        ExtrasSpent = facts.Spending.Where(s => InPeriod(s.On)).Sum(s => s.Extras);
        CommitmentsPaid = Instalments.Sum(i => i.FromHand);
        InHand = CalculateInHand();

        MonthlyReserve = Commitments.Sum(c => c.MonthlyReserve);
        Reserved = Commitments.Where(c => !c.IsPaid).Sum(c => c.MonthlyReserve);
        Essentials = UsualEssentialsOf(facts, UsualIncome);
        LimitsInput = new(Income, EssentialsSpent, ExtrasSpent, MonthlyReserve);
        Limits = ThreeLimits.Calculate(LimitsInput);
        Usual = UsualMonth.Calculate(new(UsualIncome, Essentials.Amount, MonthlyReserve));

        SavingsTotal = facts.Savings.Sum(s => s.Amount);
        SavedForEmergency = facts.Savings.Where(s => s.CountsForEmergency).Sum(s => s.Amount);
        Emergency = EmergencyFund.Calculate(new(
            [.. facts.Income.Select(i => i.Kind)], facts.Dependants, facts.HasSecondIncome, Essentials.Amount, MonthlyReserve, SavedForEmergency));

        Pending = UsualIncome > 0 ? [] : [SetupStep.Income];
        TopDebt = Commitments.Where(c => !c.IsFinished && c.YearlyRate > 0).MaxBy(c => c.YearlyRate);
        MovedToSavings = -Movements.Where(m => m.Kind is SavingsMovementKind.Transfer or SavingsMovementKind.Leftover).Sum(m => m.InHandChange);
        IsClosed = Movements.Any(m => m.Kind == SavingsMovementKind.Leftover);
        Transfer = EmergencyTransfer.Calculate(new(
            [.. facts.Income.Select(i => i.Kind)], Income - facts.CarriedIn, facts.CarriedIn, UsualIncome, Essentials.Amount, Essentials.IsEstimate, MonthlyReserve,
            Emergency.MonthlyNeed, Emergency.Target, SavedForEmergency, MovedToSavings, TopDebt?.YearlyRate ?? 0));
        Division = DivideMoney.Calculate(new(Income, InHand, Reserved, Transfer.Due));
    }

    public MoneyFacts Facts { get; }
    public ResolvedPeriod Period { get; }
    public IReadOnlyList<PaymentFact> Payments { get; }
    public IReadOnlyList<MovementFact> Movements { get; }
    public IReadOnlyList<InstalmentFact> Instalments { get; }
    public IReadOnlyList<CommitmentPicture> Commitments { get; }
    public IReadOnlyList<SetupStep> Pending { get; }

    public decimal UsualIncome { get; }
    public decimal Income { get; }
    public decimal EssentialsSpent { get; }
    public decimal ExtrasSpent { get; }
    public decimal CommitmentsPaid { get; }
    public decimal InHand { get; }

    /// <summary>What all commitments need this month, paid or not.</summary>
    public decimal MonthlyReserve { get; }

    /// <summary>The part of it that is not paid yet.</summary>
    public decimal Reserved { get; }

    /// <summary>What essentials take in a normal month, worked out and never asked for.</summary>
    public UsualEssentialsResult Essentials { get; }

    public ThreeLimitsInput LimitsInput { get; }
    public ThreeLimitsResult Limits { get; }
    public UsualMonthResult Usual { get; }
    public decimal SavingsTotal { get; }
    public decimal SavedForEmergency { get; }
    public EmergencyFundResult Emergency { get; }

    /// <summary>This month's part of what arrived for the emergency fund.</summary>
    public EmergencyTransferResult Transfer { get; }

    /// <summary>How the money in hand is divided. Every screen that names the emergency amount takes it from here.</summary>
    public DivideMoneyResult Division { get; }

    public CommitmentPicture? TopDebt { get; }

    /// <summary>What the user moved this month themselves.</summary>
    public decimal MovedToSavings { get; }

    public bool IsClosed { get; }

    /// <summary>Nothing is left over from a month in which nothing arrived.</summary>
    public bool CanHaveLeftover => Payments.Count > 0;

    public bool IsReady => Pending.Count == 0;

    /// <summary>The reasons behind the emergency amount, and that spending took from it when it did.</summary>
    public IReadOnlyList<EmergencyFact> EmergencyFacts => Division.Emergency < Transfer.Due ? [.. Transfer.Facts, EmergencyFact.Spent] : Transfer.Facts;

    /// <summary>At this month's pace.</summary>
    public int? MonthsToFinish => Transfer.Planned > 0 && SavedForEmergency < Emergency.Target ? (int)Math.Ceiling((Emergency.Target - SavedForEmergency) / Transfer.Planned) : null;

    /// <summary>What can move to savings at the end of the month: money in hand that is not reserved.</summary>
    public decimal Left => Math.Max(0, InHand - Reserved);

    public static MoneyPicture From(MoneyFacts facts) => new(facts);

    /// <param name="nameOf">The name to show for a commitment, in the user's language.</param>
    public NextStepResult NextStep(Func<CommitmentFact, string> nameOf)
    {
        var due = Commitments.Where(c => !c.IsPaid && !c.IsFinished && c.Fact.DueDayKnown && c.MonthlyReserve > 0).MinBy(c => c.Fact.NextDue)?.Fact;
        return Budget.NextStep.Choose(new(
            Facts.Today, IsReady, Income, Usual.Surplus, Division.ToCover, ExtrasSpent, Limits.ExtrasLimit, Limits.SavingsExpected, Limits.SavingsTarget,
            Division.Emergency, SavedForEmergency >= Emergency.MonthlyNeed, Math.Min(Transfer.ForDebt, Math.Max(0, Division.Left)), Facts.PlanDone,
            due is null ? null : new(nameOf(due), due.Amount, due.NextDue),
            TopDebt is null ? null : new(nameOf(TopDebt.Fact), Rounding.Money(TopDebt.YearlyRate))));
    }

    private UsualEssentialsResult UsualEssentialsOf(MoneyFacts facts, decimal income)
    {
        var history = facts.Spending.Where(s => s.On < Period.Start && s.On >= Period.Start.AddDays(-UsualEssentials.HistoryDays)).ToList();
        var days = history.Count == 0 ? 0 : Period.Start.DayNumber - history.Min(s => s.On).DayNumber;
        return UsualEssentials.Calculate(new(income, MonthlyReserve, history.Sum(s => s.Essentials), days, history.Select(s => s.On).Distinct().Count(), facts.ToldEssentials));
    }

    private bool InPeriod(DateOnly day) => day >= Period.Start;

    private CommitmentPicture Picture(CommitmentFact fact) =>
        CommitmentPictures.Build(fact, Instalments.LastOrDefault(i => i.CommitmentId == fact.Id), Period.Start, Facts.Today);

    /// <summary>Money sent straight to savings or a debt arrived too; its movement or instalment takes it out again.</summary>
    private decimal CalculateInHand()
    {
        var passedThrough = Payments.Where(p => p.Destination != PaymentDestination.Keep).Sum(p => p.Amount);
        var taken = Movements.Where(m => m.InHandChange > 0).Sum(m => m.InHandChange);
        var moved = -Movements.Where(m => m.InHandChange < 0).Sum(m => m.InHandChange);
        return MoneyInHand.Calculate(new(Income + passedThrough, taken, EssentialsSpent + ExtrasSpent, CommitmentsPaid, moved));
    }
}
