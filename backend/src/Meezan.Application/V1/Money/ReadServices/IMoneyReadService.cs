using Meezan.Application.V1.Contracts.Common;
using Meezan.Application.V1.Contracts.Money;
using Meezan.Domain.Money.Rules.Facts;

namespace Meezan.Application.V1.Money.ReadServices;

public interface IMoneyReadService
{
    Task<MoneyFacts> GetFactsAsync(string userId, DateOnly today, CancellationToken cancellationToken = default);
    Task<HomeFacts> GetHomeAsync(string userId, DateOnly today, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default);
    Task<PageDto<ExpenseDto>> GetExpensesAsync(string userId, ExpenseFilter filter, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UsualExpenseDto>> GetUsualExpensesAsync(string userId, DateOnly today, CancellationToken cancellationToken = default);
}
