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
    /// or a little before setup for a salary that has not arrived yet.
    /// </summary>
    public const string Sql = """
        DECLARE @LastStart date, @LastKind nvarchar(24);
        SELECT TOP (1) @LastStart = p.ReceivedOn, @LastKind = p.Kind
        FROM money.Payments p WHERE p.UserId = @UserId AND p.StartsPeriod = 1 ORDER BY p.ReceivedOn DESC, p.Id DESC;

        DECLARE @From date = COALESCE(@LastStart,
            CASE WHEN EXISTS (SELECT 1 FROM money.IncomeSources i WHERE i.UserId = @UserId AND i.Kind <> N'daily')
                 THEN DATEADD(day, -62, (SELECT s.SetupOn FROM money.MoneySetups s WHERE s.UserId = @UserId)) END,
            DATEFROMPARTS(YEAR(@Today), MONTH(@Today), 1));

        SELECT s.SetupOn, s.SalaryArrivedOn, s.PlannedEssentials, COALESCE(s.CommitmentsDone, 0) AS CommitmentsDone, COALESCE(s.SavingsDone, 0) AS SavingsDone,
               d.Dependants, d.HasSecondIncome,
               CAST(CASE WHEN EXISTS (SELECT 1 FROM assistant.Assessments a WHERE a.UserId = @UserId AND a.CompletedAt IS NOT NULL) THEN 1 ELSE 0 END AS bit) AS PlanDone,
               @LastKind AS LastStartKind, @LastStart AS LastStartOn,
               COALESCE((SELECT TOP (1) p.CarriedIn FROM money.Periods p WHERE p.UserId = @UserId AND p.StartOn = @LastStart), 0) AS CarriedIn
        FROM [identity].PersonalDetails d LEFT JOIN money.MoneySetups s ON s.UserId = d.UserId
        WHERE d.UserId = @UserId;

        SELECT i.Kind, i.UsualAmount, i.FromDay, i.ToDay FROM money.IncomeSources i WHERE i.UserId = @UserId ORDER BY i.Id;

        SELECT p.ReceivedOn, p.Kind, p.Amount, p.Destination FROM money.Payments p WHERE p.UserId = @UserId AND p.ReceivedOn >= @From;

        SELECT e.SpentOn, SUM(CASE WHEN c.IsEssential = 1 THEN e.Amount ELSE 0 END) AS Essentials, SUM(CASE WHEN c.IsEssential = 0 THEN e.Amount ELSE 0 END) AS Extras
        FROM money.Expenses e JOIN money.ExpenseCategories c ON c.Id = e.CategoryId
        WHERE e.UserId = @UserId AND e.SpentOn >= @From GROUP BY e.SpentOn;

        SELECT m.MovedOn, m.Kind, m.InHandChange FROM money.SavingsMovements m WHERE m.UserId = @UserId AND m.MovedOn >= @From;

        SELECT p.CommitmentId, p.PaidOn, p.Amount, p.ReservedBefore FROM money.CommitmentPayments p
        WHERE p.UserId = @UserId AND p.PaidOn >= @From AND p.Kind = N'paid' ORDER BY p.PaidOn, p.Id;

        SELECT c.Id, c.Type, c.Name, c.Amount, c.EveryMonths, c.NextDue, c.DueDayKnown, c.AlreadyReserved, c.ReservedFrom, c.PaymentsLeft, c.PaymentsTotal,
               c.YearlyRatePct, c.CashPrice, c.GameyaStartMonth, c.GameyaPayout, c.GameyaPayoutMonth, c.PayoutReceivedOn
        FROM money.Commitments c
        WHERE c.UserId = @UserId AND c.RemovedAt IS NULL
          AND (c.PaymentsLeft IS NULL OR c.PaymentsLeft > 0 OR EXISTS (SELECT 1 FROM money.CommitmentPayments p WHERE p.CommitmentId = c.Id AND p.PaidOn >= @From))
        ORDER BY c.NextDue, c.Id;

        SELECT a.Kind, a.Amount, a.CountsForEmergency FROM money.SavingsAccounts a WHERE a.UserId = @UserId AND a.RemovedAt IS NULL ORDER BY a.Id;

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
        var income = (await grid.ReadAsync<IncomeRow>()).Select(i => new IncomeFact(i.Kind, i.UsualAmount, i.FromDay, i.ToDay)).ToList();
        return new MoneyFacts(
            today, setup.SetupOn ?? today, income, setup.SalaryArrivedOn, setup.PlannedEssentials, setup.CommitmentsDone, setup.SavingsDone,
            setup.Dependants, setup.HasSecondIncome, setup.PlanDone,
            setup.LastStartOn is { } on ? new(setup.LastStartKind ?? PaymentKind.Salary, on) : null,
            setup.CarriedIn)
        {
            Payments = [.. (await grid.ReadAsync<PaymentRow>()).Select(p => new PaymentFact(p.ReceivedOn, p.Kind, p.Amount, p.Destination))],
            Spending = [.. (await grid.ReadAsync<SpentRow>()).Select(s => new SpentDayFact(s.SpentOn, s.Essentials, s.Extras))],
            Movements = [.. (await grid.ReadAsync<MovementRow>()).Select(m => new MovementFact(m.MovedOn, m.Kind, m.InHandChange))],
            Instalments = [.. (await grid.ReadAsync<InstalmentRow>()).Select(i => new InstalmentFact(i.CommitmentId, i.PaidOn, i.Amount, i.ReservedBefore))],
            Commitments = [.. (await grid.ReadAsync<CommitmentRow>()).Select(c => c.ToFact())],
            Savings = [.. (await grid.ReadAsync<SavingsRow>()).Select(s => new SavingsFact(s.Kind, s.Amount, s.CountsForEmergency))],
        };
    }
}
