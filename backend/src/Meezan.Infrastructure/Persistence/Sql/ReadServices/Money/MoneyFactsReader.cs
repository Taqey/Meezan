using Dapper;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.Services.MoneyFacts;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Common;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Money.Rows;
using System.Data.Common;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Money;

/// <summary>One round trip for everything the money rules need. Used by queries, and by commands inside their unit of work.</summary>
internal static class MoneyFactsReader
{
    /// <summary>
    /// @From is the earliest day the current month can start: the last payment that started one, the first of the month for daily income,
    /// or the setup day while nothing has arrived yet. Spending goes back 90 days more, to know the usual essentials.
    /// </summary>
    public const string Sql = $"""
        DECLARE @LastStart date, @LastKind nvarchar(24);
        SELECT TOP (1) @LastStart = p.ReceivedOn, @LastKind = p.Kind
        FROM money.Payments p WHERE p.UserId = @UserId AND p.StartsPeriod = 1 ORDER BY p.ReceivedOn DESC, p.Id DESC;

        DECLARE @From date = COALESCE(@LastStart,
            CASE WHEN EXISTS (SELECT 1 FROM money.IncomeSources i WHERE i.UserId = @UserId AND i.Kind <> N'daily')
                 THEN (SELECT s.SetupOn FROM money.MoneySetups s WHERE s.UserId = @UserId) END,
            DATEFROMPARTS(YEAR(@Today), MONTH(@Today), 1));

        SELECT s.SetupOn, s.PlannedEssentials, s.EssentialsKept,
               COALESCE((SELECT f.Amount FROM money.EmergencyAccounts f WHERE f.UserId = @UserId), 0) AS EmergencyFund,
               d.Dependants, d.HasSecondIncome,
               CAST(CASE WHEN EXISTS (SELECT 1 FROM assistant.Assessments a WHERE a.UserId = @UserId AND a.CompletedAt IS NOT NULL) THEN 1 ELSE 0 END AS bit) AS PlanDone,
               @LastKind AS LastStartKind, @LastStart AS LastStartOn,
               COALESCE((SELECT TOP (1) p.CarriedIn FROM money.Periods p WHERE p.UserId = @UserId AND p.StartOn = @LastStart), 0) AS CarriedIn
        FROM [identity].PersonalDetails d LEFT JOIN money.MoneySetups s ON s.UserId = d.UserId
        WHERE d.UserId = @UserId;

        SELECT i.Kind, i.UsualAmount FROM money.IncomeSources i WHERE i.UserId = @UserId ORDER BY i.Id;

        SELECT p.ReceivedOn, p.Kind, p.Amount, p.Destination FROM money.Payments p WHERE p.UserId = @UserId AND p.ReceivedOn >= @From;

        SELECT e.SpentOn, SUM(CASE WHEN c.IsEssential = 1 THEN e.Amount ELSE 0 END) AS Essentials, SUM(CASE WHEN c.IsEssential = 0 THEN e.Amount ELSE 0 END) AS Extras
        FROM money.Expenses e JOIN money.ExpenseCategories c ON c.Id = e.CategoryId
        WHERE e.UserId = @UserId AND e.SpentOn >= DATEADD(day, -90, @From) GROUP BY e.SpentOn;

        SELECT m.Id, m.MovedOn, m.Kind, m.InHandChange, m.EmergencyChange FROM money.SavingsMovements m WHERE m.UserId = @UserId AND m.MovedOn >= @From;

        SELECT p.CommitmentId, p.Kind, p.PaidOn, p.DueOn, p.Amount, p.ReservedBefore FROM money.CommitmentPayments p
        WHERE p.UserId = @UserId AND p.PaidOn >= @From AND p.Kind IN (N'paid', N'reserved') ORDER BY p.PaidOn, p.Id;

        SELECT c.Id, c.Type, c.Name, c.Amount, c.EveryMonths, c.NextDue, c.DueDayKnown, c.AlreadyReserved, c.ReservedFrom, c.PaymentsLeft, c.PaymentsTotal,
               c.YearlyRatePct, c.CashPrice, c.GameyaStartMonth, c.GameyaPayout, c.GameyaPayoutMonth, c.PayoutReceivedOn
        FROM money.Commitments c
        WHERE c.UserId = @UserId AND c.RemovedAt IS NULL
          AND (c.PaymentsLeft IS NULL OR c.PaymentsLeft > 0 OR EXISTS (SELECT 1 FROM money.CommitmentPayments p WHERE p.CommitmentId = c.Id AND p.PaidOn >= @From))
        ORDER BY c.NextDue, c.Id;

        SELECT a.Kind, {SavingsSql.Amount} FROM {SavingsSql.From} WHERE a.UserId = @UserId AND a.RemovedAt IS NULL ORDER BY a.Id;

        """;

    public static async Task<MoneyFacts> ReadAsync(DbConnection connection, DbTransaction? transaction, string userId, DateOnly today, CancellationToken cancellationToken)
    {
        await using var grid = await ReadSql.QueryManyAsync(connection, Sql, new { UserId = userId, Today = today }, transaction, cancellationToken);
        return await ReadAsync(grid, today);
    }

    /// <summary>Reads the results of <see cref="Sql"/>; the caller may have added more after them.</summary>
    public static async Task<MoneyFacts> ReadAsync(SqlMapper.GridReader grid, DateOnly today)
    {
        var setup = await grid.ReadFirstOrDefaultAsync<SetupRow>() ?? new SetupRow();
        var income = (await grid.ReadAsync<IncomeRow>()).Select(i => new IncomeFact(i.Kind, i.UsualAmount)).ToList();
        var payments = (await grid.ReadAsync<PaymentRow>()).Select(p => new PaymentFact(p.ReceivedOn, p.Kind, p.Amount, p.Destination)).ToList();
        var spending = (await grid.ReadAsync<SpentRow>()).Select(s => new SpentDayFact(s.SpentOn, s.Essentials, s.Extras)).ToList();
        var movements = (await grid.ReadAsync<MovementRow>()).Select(m => new MovementFact(m.MovedOn, m.Kind, m.InHandChange, m.EmergencyChange, m.Id)).ToList();
        var instalments = (await grid.ReadAsync<InstalmentRow>()).ToList();
        return new MoneyFacts(
            today, setup.SetupOn ?? today, income, setup.PlannedEssentials,
            setup.Dependants, setup.HasSecondIncome, setup.PlanDone,
            setup.LastStartOn is { } on ? new(setup.LastStartKind ?? PaymentKind.Salary, on) : null,
            setup.CarriedIn, setup.EmergencyFund, setup.EssentialsKept ?? false)
        {
            Payments = payments,
            Spending = spending,
            Movements = movements,
            Instalments = [.. instalments.Where(i => i.Kind == CommitmentPaymentKind.Paid).Select(i => new InstalmentFact(i.CommitmentId, i.PaidOn, i.Amount, i.ReservedBefore, i.DueOn))],
            SetAside = [.. instalments.Where(i => i.Kind == CommitmentPaymentKind.Reserved).Select(i => new SetAsideFact(i.CommitmentId, i.PaidOn))],
            Commitments = [.. (await grid.ReadAsync<CommitmentRow>()).Select(c => c.ToFact())],
            Savings = [.. (await grid.ReadAsync<SavingsRow>()).Select(s => new SavingsFact(s.Kind, s.Amount))],
        };
    }
}
