using Dapper;
using Meezan.Application.Common.Events;
using Meezan.Application.Common.Exceptions;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Models;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.ValueObjects;
using Meezan.Infrastructure.Persistence.Sql;
using Meezan.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace Meezan.IntegrationTests.Sql;

[Collection(SqlCollection.Name)]
public sealed class UnitOfWorkTests(SqlDatabase database)
{
    [Fact]
    public async Task The_same_expense_sent_twice_is_one_row()
    {
        await using var context = SqlDatabase.NewContext();
        var user = await SqlDatabase.AddUserAsync(context);
        var other = await SqlDatabase.AddUserAsync(context);
        var work = SqlDatabase.NewUnitOfWork(context);
        work.Money.Add(NewExpense(user, "phone-1", 85));
        work.Money.Add(NewExpense(other, "phone-1", 20));
        await work.SaveChangesAsync();

        await using var retry = SqlDatabase.NewContext();
        var retryWork = SqlDatabase.NewUnitOfWork(retry);
        retryWork.Money.Add(NewExpense(user, "phone-1", 85));
        await Assert.ThrowsAsync<DuplicateRowException>(() => retryWork.SaveChangesAsync());

        var saved = Assert.Single(await work.Money.GetExpensesByClientIdsAsync(user, ["phone-1", "phone-2"]));
        Assert.Equal(85, saved.Amount);
    }

    [Fact]
    public async Task Ten_equal_requests_at_once_write_one_expense()
    {
        await using var context = SqlDatabase.NewContext();
        var user = await SqlDatabase.AddUserAsync(context);

        var results = await Task.WhenAll(Enumerable.Range(0, 10).Select(async _ =>
        {
            await using var own = SqlDatabase.NewContext();
            var work = SqlDatabase.NewUnitOfWork(own);
            work.Money.Add(NewExpense(user, "same", 10));
            try
            {
                return await work.SaveChangesAsync();
            }
            catch (DuplicateRowException)
            {
                return 0;
            }
        }));

        Assert.Equal(1, results.Sum());
        Assert.Equal(1, await context.Expenses.CountAsync(x => x.UserId == user));
    }

    [Fact]
    public async Task A_failed_transaction_leaves_neither_rows_nor_events()
    {
        await using var context = SqlDatabase.NewContext();
        var user = await SqlDatabase.AddUserAsync(context);
        var work = SqlDatabase.NewUnitOfWork(context);

        await Assert.ThrowsAsync<InvalidOperationException>(() => work.ExecuteInTransactionAsync(async token =>
        {
            work.Money.Add(NewExpense(user, "x", 10));
            work.Enqueue(new CacheTagsChanged([CacheTags.User(user)]));
            await work.SaveChangesAsync(token);
            throw new InvalidOperationException("stop");
        }));

        Assert.Equal(0, await context.Expenses.CountAsync(x => x.UserId == user));
        Assert.Equal(0, await context.OutboxMessages.CountAsync(x => x.Payload.Contains(user)));
    }

    [Fact]
    public async Task Two_edits_of_the_same_savings_do_not_overwrite_each_other()
    {
        await using var first = SqlDatabase.NewContext();
        await using var second = SqlDatabase.NewContext();
        var user = await SqlDatabase.AddUserAsync(first);
        first.Add(SavingsAccount.Create(user, SavingsKind.Cash, 1000, null, null, false, SqlDatabase.Now));
        await first.SaveChangesAsync();
        var mine = await first.SavingsAccounts.SingleAsync(x => x.UserId == user);
        var theirs = await second.SavingsAccounts.SingleAsync(x => x.UserId == user);

        mine.Change(-600, SqlDatabase.Now);
        await SqlDatabase.NewUnitOfWork(first).SaveChangesAsync();
        theirs.Change(-600, SqlDatabase.Now);

        await Assert.ThrowsAsync<StaleRowException>(() => SqlDatabase.NewUnitOfWork(second).SaveChangesAsync());
    }

    [Fact]
    public async Task Ledger_sums_one_period_and_ignores_the_rest()
    {
        var (now, start, until) = (SqlDatabase.Now, new DateOnly(2026, 12, 1), new DateOnly(2027, 1, 1));
        await using var context = SqlDatabase.NewContext();
        var user = await SqlDatabase.AddUserAsync(context);
        var work = SqlDatabase.NewUnitOfWork(context);
        var savings = SavingsAccount.Create(user, SavingsKind.Cash, 5000, null, null, false, now);
        var fund = EmergencyAccount.Create(user, now);
        var car = Commitment.Create(user, new CommitmentTerms(CommitmentType.Car, null, 2000, 1, start, true, 5, 12, null, null, 0, null), start, now);
        work.Money.Add(Payment.Create(user, "p", PaymentKind.Salary, 20000, start, true, PaymentDestination.Keep, now));
        work.Money.Add(Expense.Create(user, "a", database.EssentialCategoryId, 300, start, null, now));
        work.Money.Add(Expense.Create(user, "b", database.ExtraCategoryId, 85.25m, start.AddDays(30), null, now));
        work.Money.Add(Expense.Create(user, "c", database.ExtraCategoryId, 999, start.AddDays(-1), null, now));
        work.Money.Add(Expense.Create(user, "d", database.ExtraCategoryId, 999, until, null, now));
        work.Commitments.Add(car);
        work.Commitments.Add(CommitmentPayment.Create(car, CommitmentPaymentKind.Paid, 2000, start, now));
        work.Commitments.Add(CommitmentPayment.Create(car, CommitmentPaymentKind.Taken, 700, start, now));
        work.Savings.Add(fund);
        work.Savings.Add(SavingsMovement.Transfer(fund, 1500, start, now));
        work.Savings.Add(SavingsMovement.Cover(savings, 400, start, now));
        await work.SaveChangesAsync();

        Assert.Equal(new PeriodLedger(20000, 300, 85.25m, 2000, 400, 1500), await work.Money.GetLedgerAsync(user, start, until));
        Assert.Equal(new PeriodLedger(0, 0, 0, 0, 0, 0), await work.Money.GetLedgerAsync("nobody", start, until));
    }

    [Fact]
    public async Task Dapper_reads_contract_values_and_days_through_the_connection_factory()
    {
        await using var context = SqlDatabase.NewContext();
        var user = await SqlDatabase.AddUserAsync(context);
        context.Add(Payment.Create(user, "p", PaymentKind.OwnerDraw, 700, SqlDatabase.Today, true, PaymentDestination.Keep, SqlDatabase.Now));
        await context.SaveChangesAsync();
        await using var connection = await new SqlConnectionFactory(TestDatabases.Sql).OpenAsync();

        var row = await connection.QuerySingleAsync<(string Kind, DateOnly ReceivedOn)>(
            "SELECT Kind, ReceivedOn FROM money.Payments WHERE UserId = @user AND ReceivedOn = @day", new { user, day = SqlDatabase.Today });

        Assert.Equal(("ownerDraw", SqlDatabase.Today), row);
    }

    [Fact]
    public async Task A_commitment_paid_once_is_active_until_it_is_paid_and_again_after_undo()
    {
        await using var context = SqlDatabase.NewContext();
        var user = await SqlDatabase.AddUserAsync(context);
        var work = SqlDatabase.NewUnitOfWork(context);
        var licence = Commitment.Create(user, new CommitmentTerms(CommitmentType.CarLicence, null, 1200, 0, SqlDatabase.Today, true, null, null, null, null, 300, null), SqlDatabase.Today, SqlDatabase.Now);
        work.Commitments.Add(licence);
        await work.SaveChangesAsync();
        Assert.Single(await work.Commitments.GetActiveAsync(user));

        var payment = CommitmentPayment.Create(licence, CommitmentPaymentKind.Paid, 1200, SqlDatabase.Today, SqlDatabase.Now);
        work.Commitments.Add(payment);
        licence.MarkPaid(licence.NextDue, SqlDatabase.Today);
        await work.SaveChangesAsync();
        Assert.Empty(await work.Commitments.GetActiveAsync(user));

        licence.UndoPaid(payment);
        work.Commitments.Remove(payment);
        await work.SaveChangesAsync();
        Assert.Equal(300, Assert.Single(await work.Commitments.GetActiveAsync(user)).AlreadyReserved);
    }

    private Expense NewExpense(string user, string clientId, decimal amount) =>
        Expense.Create(user, clientId, database.ExtraCategoryId, amount, SqlDatabase.Today, null, SqlDatabase.Now);
}
