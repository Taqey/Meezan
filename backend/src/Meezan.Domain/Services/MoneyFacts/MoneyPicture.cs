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
        Period = ResolvePeriod(facts);
        Payments = [.. facts.Payments.Where(p => InPeriod(p.On))];
        Movements = [.. facts.Movements.Where(m => InPeriod(m.On))];
        Instalments = [.. facts.Instalments.Where(i => InPeriod(i.On))];
        Commitments = [.. facts.Commitments.Select(Picture)];

        UsualIncome = facts.Income.Sum(i => i.UsualAmount ?? 0);
        Income = PeriodIncome.Calculate(new(IsSalaried, Period.IsFirst, Period.Share, UsualIncome, [.. Payments.Select(p => new PeriodPayment(p.Kind, p.Amount, p.Destination))], facts.CarriedIn));
        EssentialsSpent = facts.Spending.Where(s => InPeriod(s.On)).Sum(s => s.Essentials);
        ExtrasSpent = facts.Spending.Where(s => InPeriod(s.On)).Sum(s => s.Extras);
        CommitmentsPaid = Instalments.Sum(i => i.FromHand);
        InHand = CalculateInHand();

        MonthlyReserve = Commitments.Sum(c => c.MonthlyReserve);
        Reserved = Commitments.Where(c => !c.IsPaid).Sum(c => c.MonthlyReserve);
        Essentials = UsualEssentialsOf(facts, UsualIncome);
        // The estimate follows what really arrived this month, which can be less than usual.
        var thisMonth = Period.Share > 0 ? UsualEssentialsOf(facts, Income / Period.Share) : Essentials;
        LimitsInput = new(Income, thisMonth.Amount, EssentialsSpent, ExtrasSpent, MonthlyReserve, Period.Share);
        Limits = ThreeLimits.Calculate(LimitsInput);
        Usual = UsualMonth.Calculate(new(UsualIncome, Essentials.Amount, MonthlyReserve));

        SavingsTotal = facts.Savings.Sum(s => s.Amount);
        SavedForEmergency = facts.Savings.Where(s => s.CountsForEmergency).Sum(s => s.Amount);
        Emergency = EmergencyFund.Calculate(new(
            [.. facts.Income.Select(i => i.Kind)], facts.Dependants, facts.HasSecondIncome, Essentials.Amount, MonthlyReserve, SavedForEmergency, Usual.Surplus));

        Pending = PendingSteps(facts);
        TopDebt = Commitments.Where(c => !c.IsFinished && c.YearlyRate > 0).MaxBy(c => c.YearlyRate);
        MovedThisPeriod = Movements.Any(m => m.Kind == SavingsMovementKind.Transfer);
        IsClosed = Movements.Any(m => m.Kind == SavingsMovementKind.Leftover);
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
    public CommitmentPicture? TopDebt { get; }
    public bool MovedThisPeriod { get; }
    public bool IsClosed { get; }

    public bool IsSalaried => Facts.Income.Any(i => i.Kind == IncomeKind.Salary);

    /// <summary>Nobody without a salary has anything left over from a month in which nothing arrived.</summary>
    public bool CanHaveLeftover => IsSalaried || Payments.Count > 0;

    public bool IsReady => Pending.Count == 0;

    /// <summary>What can move to savings at the end of the month: money in hand that is not reserved.</summary>
    public decimal Left => Math.Max(0, InHand - Reserved);

    public static MoneyPicture From(MoneyFacts facts) => new(facts);

    /// <param name="nameOf">The name to show for a commitment, in the user's language.</param>
    public NextStepResult NextStep(Func<CommitmentFact, string> nameOf)
    {
        var due = Commitments.Where(c => !c.IsPaid && !c.IsFinished && c.Fact.DueDayKnown && c.MonthlyReserve > 0).MinBy(c => c.Fact.NextDue)?.Fact;
        return Budget.NextStep.Choose(new(
            Facts.Today, IsReady, Income, Usual.Surplus, InHand, ExtrasSpent, Limits.ExtrasLimit, Limits.SavingsExpected, Limits.SavingsTarget,
            Emergency.SuggestedTransfer, MovedThisPeriod, Facts.PlanDone,
            due is null ? null : new(nameOf(due), due.Amount, due.NextDue),
            TopDebt is null ? null : new(nameOf(TopDebt.Fact), Rounding.Money(TopDebt.YearlyRate))));
    }

    private static ResolvedPeriod ResolvePeriod(MoneyFacts facts)
    {
        var salary = facts.Income.FirstOrDefault(i => i.Kind == IncomeKind.Salary);
        var arrived = facts.SalaryArrivedOn is not null ? true : salary is not null && InPaydayRange(facts.SetupDay, salary) ? false : (bool?)null;
        return MoneyPeriod.Resolve(new(facts.Today, facts.SalaryArrivedOn ?? facts.SetupDay, [.. facts.Income.Select(i => i.Kind)], salary?.FromDay, arrived, facts.LastStart));
    }

    /// <summary>Inside the range the user was asked whether the salary arrived. The range may cross the end of the month.</summary>
    private static bool InPaydayRange(DateOnly day, IncomeFact salary)
    {
        if (salary is not { FromDay: { } from, ToDay: { } to }) return false;
        return from <= to ? day.Day >= from && day.Day <= to : day.Day >= from || day.Day <= to;
    }

    private static List<SetupStep> PendingSteps(MoneyFacts facts)
    {
        var pending = new List<SetupStep>();
        if (facts.Income.Sum(i => i.UsualAmount ?? 0) <= 0) pending.Add(SetupStep.Income);
        if (facts.Income.Any(i => i is { Kind: IncomeKind.Salary, FromDay: null })) pending.Add(SetupStep.Payday);
        return pending;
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
