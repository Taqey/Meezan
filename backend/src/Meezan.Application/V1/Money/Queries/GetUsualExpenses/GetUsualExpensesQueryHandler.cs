using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Money;
using Meezan.Application.V1.Money.ReadServices;

namespace Meezan.Application.V1.Money.Queries.GetUsualExpenses;

public sealed class GetUsualExpensesQueryHandler(IMoneyReadService money, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<GetUsualExpensesQuery, ApiResponse<IReadOnlyList<UsualExpenseDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<UsualExpenseDto>>> Handle(GetUsualExpensesQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<UsualExpenseDto>>.Success(await money.GetUsualExpensesAsync(currentUser.RequiredId(), time.CairoToday(), cancellationToken), Messages.Done);
}
