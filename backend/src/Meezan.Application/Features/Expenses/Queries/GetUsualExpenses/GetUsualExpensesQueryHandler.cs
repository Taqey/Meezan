using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Expenses.Queries.GetUsualExpenses;

public sealed class GetUsualExpensesQueryHandler(IMoneyReadService money, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<GetUsualExpensesQuery, ApiResponse<IReadOnlyList<UsualExpenseDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<UsualExpenseDto>>> Handle(GetUsualExpensesQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<UsualExpenseDto>>.Success(await money.GetUsualExpensesAsync(currentUser.RequiredId(), time.CairoToday(), cancellationToken), Messages.Done);
}
