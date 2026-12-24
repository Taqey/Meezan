using Meezan.Domain.Entities.Money;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.Services.Budget;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.UnitTests.Domain;

public sealed class MoneyPictureTests
{
    private static readonly DateOnly Today = new(2026, 12, 24);
    private static readonly DateOnly PayDay = new(2026, 12, 1);

    private static readonly MoneyFacts Salaried = new(
        Today, new(2026, 10, 1), [new(IncomeKind.Salary, 9000)], ToldEssentials: 3000,
        LastStart: new(PaymentKind.Salary, PayDay))
    {
        Payments = [new(PayDay, PaymentKind.Salary, 9000)],
    };

    [Fact]
    public void Only_the_current_month_counts()
    {
        var picture = MoneyPicture.From(Salaried with { Spending = [new(new(2026, 11, 30), 500, 500), new(new(2026, 12, 3), 200, 100)] });

        Assert.Equal(8700, picture.InHand);
        Assert.Equal(200, picture.EssentialsSpent);
        Assert.Equal(100, picture.ExtrasSpent);
    }

    [Fact]
    public void Money_sent_to_savings_never_passes_through_the_hand()
    {
        var picture = MoneyPicture.From(Salaried with
        {
            Payments = [.. Salaried.Payments, new(Today, PaymentKind.Bonus, 700, PaymentDestination.Savings)],
            Movements = [new(Today, SavingsMovementKind.PaymentShare, -700)],
        });

        Assert.Equal(9000, picture.InHand);
        Assert.Equal(9000, picture.Income);
    }

    [Fact]
    public void Reserved_money_is_shown_and_never_taken_off()
    {
        var picture = MoneyPicture.From(Salaried with { Commitments = [Instalment(1500)] });

        Assert.Equal(9000, picture.InHand);
        Assert.Equal(1500, picture.Reserved);
        Assert.Equal(7500, picture.Left);
    }

    [Fact]
    public void A_paid_instalment_leaves_the_hand_and_the_reserve()
    {
        var picture = MoneyPicture.From(Salaried with { Commitments = [Instalment(1500)], Instalments = [new(1, Today, 1500, 0)] });

        Assert.Equal(7500, picture.InHand);
        Assert.Equal(0, picture.Reserved);
        Assert.Equal(1500, picture.MonthlyReserve);
    }

    [Fact]
    public void The_money_in_hand_is_divided_and_nothing_is_taken_off()
    {
        var facts = Salaried with { ToldEssentials = null, Commitments = [Instalment(1500)] };

        var picture = MoneyPicture.From(facts);
        Assert.Equal(new(1500, 1800, 5700, 0), picture.Division);
        Assert.Equal(9000, picture.InHand);
        Assert.Equal((StepCode.FillEmergency, 1800), (Step(picture).Code, Step(picture).Amount));

        // Moved: done for this month. A later bonus adds only its own part.
        var moved = facts with { Movements = [new(Today, SavingsMovementKind.Transfer, -1800, 1800)], EmergencyFund = 1800 };
        Assert.Equal(new(1500, 0, 5700, 0), MoneyPicture.From(moved).Division);
        Assert.NotEqual(StepCode.FillEmergency, Step(MoneyPicture.From(moved)).Code);
        Assert.Equal(200, MoneyPicture.From(moved with { Payments = [.. facts.Payments, new(Today, PaymentKind.Bonus, 1000)] }).Division.Emergency);
    }

    [Fact]
    public void The_emergency_fund_is_not_savings()
    {
        var picture = MoneyPicture.From(Salaried with { EmergencyFund = 2000, Savings = [new(SavingsKind.Cash, 50000)] });

        Assert.Equal(50000, picture.SavingsTotal);
        Assert.False(picture.IsFundFull);
        Assert.Equal(EmergencyFact.UnderMonth, picture.EmergencyFacts[0]);
    }

    [Fact]
    public void Using_the_fund_is_not_income_and_nothing_is_asked_back_this_month()
    {
        var facts = Salaried with { EmergencyFund = 1000, Movements = [new(Today, SavingsMovementKind.Cover, 500, -500)] };

        var picture = MoneyPicture.From(facts);

        Assert.Equal((9500, 9000), (picture.InHand, picture.Income));
        Assert.Equal(MoneyPicture.From(Salaried).Limits, picture.Limits);
        Assert.Equal(0, picture.Division.Emergency);
        Assert.Contains(EmergencyFact.Taken, picture.EmergencyFacts);
    }

    [Fact]
    public void Money_borrowed_this_month_asks_for_nothing_before_its_own_month()
    {
        var loan = Instalment(500) with { Type = CommitmentType.Loan, NextDue = new(2027, 1, 20), ReservedFrom = new(2027, 1, 1) };

        Assert.Empty(MoneyPicture.From(Salaried with { Commitments = [loan] }).Tasks(c => ""));
        Assert.Single(MoneyPicture.From(Salaried with { Commitments = [loan with { NextDue = new(2026, 12, 28) }] }).Tasks(c => ""));
    }

    [Fact]
    public void A_share_set_aside_is_done_and_still_in_hand()
    {
        var school = new CommitmentFact(1, CommitmentType.School, null, 15000, 12, new(2027, 6, 15), true, 0, new(2026, 12, 1), 3);
        var before = MoneyPicture.From(Salaried with { Commitments = [school] });
        var after = MoneyPicture.From(Salaried with { Commitments = [school], SetAside = [new(1, Today)] });

        Assert.Equal((MonthTaskKind.SetAside, false), (before.Tasks(c => "")[0].Kind, before.Tasks(c => "")[0].IsDone));
        Assert.True(after.Tasks(c => "")[0].IsDone);
        Assert.Equal(before.Division, after.Division);
        Assert.Equal(before.InHand, after.InHand);
    }

    [Fact]
    public void Spending_eats_the_emergency_part_and_then_the_commitments()
    {
        var facts = Salaried with { ToldEssentials = null, Commitments = [Instalment(1500)] };

        var part = MoneyPicture.From(facts with { Spending = [new(Today, 6500, 0)] });
        Assert.Equal(new(1500, 1000, 0, 0), part.Division);
        Assert.Contains(EmergencyFact.Spent, part.EmergencyFacts);

        var over = MoneyPicture.From(facts with { Spending = [new(Today, 7800, 0)] });
        Assert.Equal(new(1500, 0, -300, 300), over.Division);
        Assert.Equal((StepCode.CoverOverspend, 300), (Step(over).Code, Step(over).Amount));
    }

    [Fact]
    public void Paying_something_saved_for_over_months_takes_only_this_months_part()
    {
        var picture = MoneyPicture.From(Salaried with { Instalments = [new(1, Today, 15000, 12500)] });

        Assert.Equal(6500, picture.InHand);
    }

    [Fact]
    public void Every_past_month_adds_its_reserve()
    {
        // 15,000 due in June, recorded in October with nothing set aside: 8 months at 1,875.
        var school = new CommitmentFact(1, CommitmentType.School, null, 15000, 6, new(2027, 6, 15), true, 0, new(2026, 10, 1), 3);

        var commitment = MoneyPicture.From(Salaried with { Commitments = [school] }).Commitments[0];

        Assert.Equal(3750, commitment.ReservedSoFar);
        Assert.Equal(1875, commitment.MonthlyReserve);
        Assert.Equal(5625, commitment.ReservedNow);
    }

    [Fact]
    public void Setup_asks_for_the_salary_and_nothing_else()
    {
        Assert.Equal([SetupStep.Income], MoneyPicture.From(new(Today, Today, [new(IncomeKind.Salary)])).Pending);
        Assert.Equal([SetupStep.Income], MoneyPicture.From(new(Today, Today, [new(IncomeKind.Daily)])).Pending);
    }

    [Fact]
    public void Usual_essentials_come_from_the_income_and_then_from_the_records()
    {
        var facts = Salaried with { ToldEssentials = null };
        var first = MoneyPicture.From(facts with { Spending = [new(new(2026, 12, 3), 900, 0)] });
        Assert.Equal(new(4500, IsEstimate: true), first.Essentials);
        Assert.Equal((2700, 1800), (first.Limits.ExtrasLimit, first.Usual.Surplus));

        // Thirty days before this month, 100 a day. What came earlier than 90 days and this month's own spending stay out.
        var month = Enumerable.Range(1, 30).Select(i => new SpentDayFact(PayDay.AddDays(-i), 100, 50));
        var later = MoneyPicture.From(facts with { Spending = [.. month, new(PayDay.AddDays(-91), 9999, 0), new(Today, 700, 0)] });
        Assert.Equal(new(3000, IsEstimate: false), later.Essentials);
        Assert.Equal(9000, later.Emergency.Target);
    }

    [Fact]
    public void Nothing_is_in_hand_before_it_is_recorded_and_no_estimate_takes_from_it()
    {
        var facts = new MoneyFacts(Today, Today, [new(IncomeKind.Salary, 8000)]);
        Assert.Equal(0, MoneyPicture.From(facts).InHand);

        var paid = MoneyPicture.From(facts with { LastStart = new(PaymentKind.Salary, Today), Payments = [new(Today, PaymentKind.Salary, 8000)] });
        Assert.Equal((8000, 8000, 2400), (paid.InHand, paid.Limits.SavingsExpected, paid.Limits.ExtrasLimit));
    }

    [Fact]
    public void The_nearest_payment_is_the_next_step_when_it_is_two_days_away()
    {
        var facts = Salaried with { Commitments = [Instalment(1500) with { NextDue = new(2026, 12, 26) }] };

        var step = MoneyPicture.From(facts).NextStep(c => c.Type.ToString());

        Assert.Equal(new(StepCode.DueSoon, 1500, "Mobile", On: new(2026, 12, 26)), step);
    }

    [Fact]
    public void Only_a_salary_is_counted_before_it_arrives()
    {
        var freelancer = MoneyPicture.From(new(Today, Today, [new(IncomeKind.Freelance, 6000)]));

        Assert.Equal((0, false), (freelancer.InHand, freelancer.CanHaveLeftover));
        Assert.True(MoneyPicture.From(Salaried).CanHaveLeftover);
    }

    private static NextStepResult Step(MoneyPicture picture) => picture.NextStep(c => c.Type.ToString());

    private static CommitmentFact Instalment(decimal amount) =>
        new(1, CommitmentType.Mobile, null, amount, 1, new(2027, 1, 1), true, 0, new(2026, 10, 1), 8);
}
