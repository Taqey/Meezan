using Meezan.Application.Common.Exceptions;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Money;
using Meezan.Application.Features.Commitments.Common.Helpers;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Features.Income.Common.Helpers;

/// <summary>What a payment does besides being recorded, and how to take it back. Everything it writes carries the payment's timestamp.</summary>
public static class Payments
{
    public static bool CanStartMonth(PaymentKind kind) => kind is PaymentKind.Salary or PaymentKind.Job or PaymentKind.OwnerDraw;

    /// <summary>Only money that arrives after the last start opens a new month; a second job on the same day joins it.</summary>
    public static bool StartsMonth(PaymentKind kind, DateOnly on, MoneyFacts facts) => CanStartMonth(kind) && (facts.LastStart is null || on > facts.LastStart.On);

    /// <summary>Closes the old month on that day and opens the new one. What was left goes where the user said; without an answer it stays in the old month.</summary>
    public static async Task StartMonthAsync(IUnitOfWork work, MoneyFacts facts, Payment payment, LeftoverDestination? leftover, CancellationToken cancellationToken)
    {
        var old = MoneyPicture.From(facts);
        var closing = payment.ReceivedOn > old.Period.Start ? MoneyPicture.From(facts.Until(payment.ReceivedOn)) : null;
        var left = closing is { CanHaveLeftover: true } ? closing.Left : 0;
        var carried = left > 0 && leftover == LeftoverDestination.Keep ? left : 0;
        if (left > 0 && leftover == LeftoverDestination.Savings)
        {
            var cash = await work.Savings.GetCashAccountAsync(payment.UserId, payment.CreatedAt, cancellationToken);
            cash.Change(left, payment.CreatedAt);
            work.Savings.Add(SavingsMovement.Leftover(cash, left, payment.ReceivedOn.AddDays(-1), payment.CreatedAt));
        }

        if (await work.Money.GetOpenPeriodAsync(payment.UserId, cancellationToken) is { } open)
        {
            // Another copy of this request opened its month after the facts were read. A second try sees it.
            if (open.StartOn >= payment.ReceivedOn) throw new StaleRowException("The month was already started.");
            open.End(payment.ReceivedOn);
            if (left > 0 && leftover is { } destination) open.SettleLeftover(destination, left, payment.CreatedAt);
            await work.SaveChangesAsync(cancellationToken);
        }

        work.Money.Add(Period.Start(payment.UserId, payment.ReceivedOn, PeriodStart.Payment, carried));
    }

    /// <summary>The last salary is the usual one, so nobody is asked for it apart from recording it. The first money recorded also opens the setup.</summary>
    public static async Task LearnSalaryAsync(IUnitOfWork work, Payment payment, DateOnly today, CancellationToken cancellationToken)
    {
        if (payment.Kind != PaymentKind.Salary) return;
        if (await work.Money.GetSetupAsync(payment.UserId, cancellationToken) is null) work.Money.Add(MoneySetup.Create(payment.UserId, today, payment.CreatedAt));
        (await work.Money.GetIncomeSourcesAsync(payment.UserId, cancellationToken)).FirstOrDefault(s => s.Kind == IncomeKind.Salary)?.SetUsualAmount(payment.Amount, payment.CreatedAt);
    }

    public static async Task MoveToSavingsAsync(IUnitOfWork work, Payment payment, CancellationToken cancellationToken)
    {
        var cash = await work.Savings.GetCashAccountAsync(payment.UserId, payment.CreatedAt, cancellationToken);
        cash.Change(payment.Amount, payment.CreatedAt);
        work.Savings.Add(SavingsMovement.FromPayment(cash, payment, payment.Amount, payment.CreatedAt));
    }

    /// <summary>Pays borrowed money, nearest first, in part when the payment does not cover it. False when nothing is owed.</summary>
    public static async Task<bool> PayBorrowedAsync(IUnitOfWork work, Payment payment, CancellationToken cancellationToken)
    {
        var rest = payment.Amount;
        foreach (var debt in (await work.Commitments.GetActiveAsync(payment.UserId, cancellationToken)).Where(c => c.Type == CommitmentType.Borrowed))
        {
            if (rest <= 0) break;
            var paid = Math.Min(rest, debt.Amount);
            work.Commitments.Add(CommitmentPayment.Create(debt, CommitmentPaymentKind.Paid, paid, payment.ReceivedOn, payment.CreatedAt));
            if (paid == debt.Amount) debt.MarkPaid(debt.NextDue.AddMonths(debt.EveryMonths), payment.ReceivedOn);
            else debt.Edit(debt.ToTerms() with { Amount = debt.Amount - paid }, debt.ReservedFrom);
            rest -= paid;
        }

        return rest < payment.Amount;
    }

    public static async Task UndoAsync(IUnitOfWork work, Payment payment, CancellationToken cancellationToken)
    {
        if (payment.StartsPeriod) await UndoMonthAsync(work, payment, cancellationToken);
        if (payment.Destination == PaymentDestination.Debt) await UndoBorrowedAsync(work, payment, cancellationToken);
        if (await work.Savings.GetMovementOfPaymentAsync(payment.UserId, payment.Id, cancellationToken) is { } share) Undo(work, share, payment.CreatedAt);
        work.Money.Remove(payment);
    }

    private static async Task UndoMonthAsync(IUnitOfWork work, Payment payment, CancellationToken cancellationToken)
    {
        if (await work.Savings.GetLatestMovementAsync(payment.UserId, SavingsMovementKind.Leftover, cancellationToken) is { } leftover && leftover.CreatedAt == payment.CreatedAt) Undo(work, leftover, payment.CreatedAt);
        if (await work.Money.GetOpenPeriodAsync(payment.UserId, cancellationToken) is not { } period || period.StartOn != payment.ReceivedOn) return;

        work.Money.Remove(period);
        await work.SaveChangesAsync(cancellationToken);
        (await work.Money.GetPreviousPeriodAsync(payment.UserId, payment.ReceivedOn, cancellationToken))?.Reopen();
    }

    private static async Task UndoBorrowedAsync(IUnitOfWork work, Payment payment, CancellationToken cancellationToken)
    {
        var sameDay = await work.Commitments.GetPaymentsAsync(payment.UserId, payment.ReceivedOn, payment.ReceivedOn.AddDays(1), cancellationToken);
        foreach (var instalment in sameDay.Where(p => p.CreatedAt == payment.CreatedAt))
        {
            if (await work.Commitments.GetAsync(payment.UserId, instalment.CommitmentId, cancellationToken) is { } debt)
            {
                var wasPartial = debt.PaymentsLeft != 0 && debt.NextDue == instalment.DueOn;
                if (wasPartial) debt.Edit(debt.ToTerms() with { Amount = debt.Amount + instalment.Amount }, debt.ReservedFrom);
                else debt.UndoPaid(instalment);
            }

            work.Commitments.Remove(instalment);
        }
    }

    private static void Undo(IUnitOfWork work, SavingsMovement movement, DateTime now)
    {
        movement.SavingsAccount?.Change(-movement.SavingsChange, now);
        work.Savings.Remove(movement);
    }
}
