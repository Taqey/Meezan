using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Common;
using Meezan.Application.V1.Contracts.Money;
using Meezan.Application.V1.Money.ReadServices;

namespace Meezan.Application.V1.Money.Queries.GetExpenses;

public sealed class GetExpensesQueryHandler(IMoneyReadService money, ICurrentUser currentUser) : IRequestHandler<GetExpensesQuery, ApiResponse<PageDto<ExpenseDto>>>
{
    public async Task<ApiResponse<PageDto<ExpenseDto>>> Handle(GetExpensesQuery request, CancellationToken cancellationToken)
    {
        var filter = new ExpenseFilter(request.From, request.To, request.CategoryId, request.Page, request.PageSize);
        return ApiResponse<PageDto<ExpenseDto>>.Success(await money.GetExpensesAsync(currentUser.RequiredId(), filter, cancellationToken), Messages.Done);
    }
}
