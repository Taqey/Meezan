using Meezan.Application.Common.Models;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Common.Interfaces.Repositories;

/// <summary>Setup, income, months, payments and expenses. Every method is limited to one user.</summary>
public interface IMoneyRepository
{
    /// <summary>Everything the money rules need, as saved so far in this unit of work. Call it after SaveChanges.</summary>
    Task<MoneyFacts> GetFactsAsync(string userId, DateOnly today, CancellationToken cancellationToken = default);

    Task<MoneySetup?> GetSetupAsync(string userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<IncomeSource>> GetIncomeSourcesAsync(string userId, CancellationToken cancellationToken = default);

    Task<Period?> GetOpenPeriodAsync(string userId, CancellationToken cancellationToken = default);
    Task<Period?> GetPeriodOnAsync(string userId, DateOnly day, CancellationToken cancellationToken = default);
    Task<Period?> GetPreviousPeriodAsync(string userId, DateOnly before, CancellationToken cancellationToken = default);

    Task<Payment?> GetPaymentByClientIdAsync(string userId, string clientId, CancellationToken cancellationToken = default);
    Task<Payment?> GetPaymentAsync(string userId, long id, CancellationToken cancellationToken = default);
    Task<Payment?> GetLatestPaymentAsync(string userId, CancellationToken cancellationToken = default);

    Task<Expense?> GetExpenseAsync(string userId, long id, CancellationToken cancellationToken = default);

    /// <summary>The ones already recorded, so a retried batch adds only what is missing.</summary>
    Task<IReadOnlyList<Expense>> GetExpensesByClientIdsAsync(string userId, IReadOnlyCollection<string> clientIds, CancellationToken cancellationToken = default);

    /// <summary>The ids among these that exist, are active and are items, not groups.</summary>
    Task<IReadOnlyDictionary<int, bool>> GetEssentialFlagsAsync(IReadOnlyCollection<int> categoryIds, CancellationToken cancellationToken = default);

    /// <summary>Sums of the saved rows from <paramref name="from"/> until the day before <paramref name="until"/>. Call it after SaveChanges.</summary>
    Task<PeriodLedger> GetLedgerAsync(string userId, DateOnly from, DateOnly until, CancellationToken cancellationToken = default);

    void Add(MoneySetup setup);
    void Add(IncomeSource source);
    void Remove(IncomeSource source);
    void Add(Period period);
    void Remove(Period period);
    void Add(Payment payment);
    void Remove(Payment payment);
    void Add(Expense expense);
    void Remove(Expense expense);
}
