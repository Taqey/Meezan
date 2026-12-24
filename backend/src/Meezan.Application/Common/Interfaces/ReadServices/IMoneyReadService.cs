using Meezan.Application.Common.Models;
using Meezan.Application.Features.Dashboard.Common.Models;
using Meezan.Application.Features.Expenses.Common.Dtos;
using Meezan.Application.Features.Expenses.Common.Models;
using Meezan.Application.Features.Expenses.Queries.GetBreakdown;
using Meezan.Application.Features.Expenses.Queries.GetCategories;
using Meezan.Application.Features.Expenses.Queries.GetUsualExpenses;
using Meezan.Application.Features.Savings.Common.Dtos;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Common.Interfaces.ReadServices;

public interface IMoneyReadService
{
    Task<MoneyFacts> GetFactsAsync(string userId, DateOnly today, CancellationToken cancellationToken = default);
    Task<HomeFacts> GetHomeAsync(string userId, DateOnly today, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default);
    Task<PageDto<ExpenseDto>> GetExpensesAsync(string userId, ExpenseFilter filter, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UsualExpenseDto>> GetUsualExpensesAsync(string userId, DateOnly today, CancellationToken cancellationToken = default);

    /// <summary>Daily totals from a day on, and the payments that started months.</summary>
    Task<SpendingHistory> GetSpendingAsync(string userId, DateOnly from, bool withoutRent, CancellationToken cancellationToken = default);

    /// <summary>By group, or by the items of one group. The end day is not included.</summary>
    Task<IReadOnlyList<BreakdownSliceDto>> GetBreakdownAsync(string userId, DateOnly from, DateOnly until, int? parentId, bool withoutRent, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SavingsDto>> GetSavingsAsync(string userId, CancellationToken cancellationToken = default);
}
