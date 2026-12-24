using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Models;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Services.MoneyFacts;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Money;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Meezan.Infrastructure.Persistence.Sql.Repositories;

internal sealed class MoneyRepository(MeezanDbContext context) : IMoneyRepository
{
    public async Task<MoneyFacts> GetFactsAsync(string userId, DateOnly today, CancellationToken cancellationToken = default)
    {
        await context.Database.OpenConnectionAsync(cancellationToken);
        try
        {
            return await MoneyFactsReader.ReadAsync(context.Database.GetDbConnection(), context.Database.CurrentTransaction?.GetDbTransaction(), userId, today, cancellationToken);
        }
        finally
        {
            await context.Database.CloseConnectionAsync();
        }
    }

    public Task<MoneySetup?> GetSetupAsync(string userId, CancellationToken cancellationToken = default) =>
        context.MoneySetups.SingleOrDefaultAsync(x => x.UserId == userId, cancellationToken);

    public async Task<IReadOnlyList<IncomeSource>> GetIncomeSourcesAsync(string userId, CancellationToken cancellationToken = default) =>
        await context.IncomeSources.Where(x => x.UserId == userId).OrderBy(x => x.Id).ToListAsync(cancellationToken);

    public Task<Period?> GetOpenPeriodAsync(string userId, CancellationToken cancellationToken = default) =>
        context.Periods.SingleOrDefaultAsync(x => x.UserId == userId && x.EndOn == null, cancellationToken);

    public Task<Period?> GetPeriodOnAsync(string userId, DateOnly day, CancellationToken cancellationToken = default) =>
        context.Periods.Where(x => x.UserId == userId && x.StartOn <= day && (x.EndOn == null || x.EndOn > day))
            .OrderByDescending(x => x.StartOn).FirstOrDefaultAsync(cancellationToken);

    public Task<Period?> GetPreviousPeriodAsync(string userId, DateOnly before, CancellationToken cancellationToken = default) =>
        context.Periods.Where(x => x.UserId == userId && x.StartOn < before).OrderByDescending(x => x.StartOn).FirstOrDefaultAsync(cancellationToken);

    public Task<Payment?> GetPaymentByClientIdAsync(string userId, string clientId, CancellationToken cancellationToken = default) =>
        context.Payments.SingleOrDefaultAsync(x => x.UserId == userId && x.ClientId == clientId, cancellationToken);

    public Task<Payment?> GetPaymentAsync(string userId, long id, CancellationToken cancellationToken = default) =>
        context.Payments.SingleOrDefaultAsync(x => x.UserId == userId && x.Id == id, cancellationToken);

    public Task<Payment?> GetLatestPaymentAsync(string userId, CancellationToken cancellationToken = default) =>
        context.Payments.Where(x => x.UserId == userId).OrderByDescending(x => x.ReceivedOn).ThenByDescending(x => x.Id).FirstOrDefaultAsync(cancellationToken);

    public Task<Expense?> GetExpenseAsync(string userId, long id, CancellationToken cancellationToken = default) =>
        context.Expenses.SingleOrDefaultAsync(x => x.UserId == userId && x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Expense>> GetExpensesByClientIdsAsync(string userId, IReadOnlyCollection<string> clientIds, CancellationToken cancellationToken = default) =>
        await context.Expenses.Where(x => x.UserId == userId && clientIds.Contains(x.ClientId)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyDictionary<int, bool>> GetEssentialFlagsAsync(IReadOnlyCollection<int> categoryIds, CancellationToken cancellationToken = default) =>
        await context.ExpenseCategories.Where(x => categoryIds.Contains(x.Id) && x.IsActive && x.ParentId != null)
            .ToDictionaryAsync(x => x.Id, x => x.IsEssential, cancellationToken);

    public Task<PeriodLedger> GetLedgerAsync(string userId, DateOnly from, DateOnly until, CancellationToken cancellationToken = default) =>
        context.Database.SqlQuery<PeriodLedger>($"""
            SELECT
                (SELECT COALESCE(SUM(p.Amount), 0) FROM money.Payments p
                    WHERE p.UserId = {userId} AND p.ReceivedOn >= {from} AND p.ReceivedOn < {until}) AS Received,
                e.Essentials, e.Extras,
                (SELECT COALESCE(SUM(c.Amount), 0) FROM money.CommitmentPayments c
                    WHERE c.UserId = {userId} AND c.PaidOn >= {from} AND c.PaidOn < {until} AND c.Kind = N'paid') AS CommitmentsPaid,
                m.CoveredOrBorrowed, m.MovedToSavings
            FROM (SELECT COALESCE(SUM(CASE WHEN g.IsEssential = 1 THEN x.Amount END), 0) AS Essentials,
                         COALESCE(SUM(CASE WHEN g.IsEssential = 0 THEN x.Amount END), 0) AS Extras
                  FROM money.Expenses x JOIN money.ExpenseCategories g ON g.Id = x.CategoryId
                  WHERE x.UserId = {userId} AND x.SpentOn >= {from} AND x.SpentOn < {until}) e
            CROSS JOIN (SELECT COALESCE(SUM(CASE WHEN s.InHandChange > 0 THEN s.InHandChange END), 0) AS CoveredOrBorrowed,
                               COALESCE(SUM(CASE WHEN s.InHandChange < 0 THEN -s.InHandChange END), 0) AS MovedToSavings
                        FROM money.SavingsMovements s
                        WHERE s.UserId = {userId} AND s.MovedOn >= {from} AND s.MovedOn < {until}) m
            """).SingleAsync(cancellationToken);

    public void Add(MoneySetup setup) => context.Add(setup);

    public void Add(IncomeSource source) => context.Add(source);

    public void Remove(IncomeSource source) => context.Remove(source);

    public void Add(Period period) => context.Add(period);

    public void Remove(Period period) => context.Remove(period);

    public void Add(Payment payment) => context.Add(payment);

    public void Remove(Payment payment) => context.Remove(payment);

    public void Add(Expense expense) => context.Add(expense);

    public void Remove(Expense expense) => context.Remove(expense);
}
