using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Expenses.Common.Dtos;
using Meezan.Application.Features.Expenses.Common.Models;

namespace Meezan.Application.Features.Expenses.Queries.GetExpenses;

public sealed class GetExpensesQueryHandler(IMoneyReadService money, ICurrentUser currentUser) : IRequestHandler<GetExpensesQuery, ApiResponse<PageDto<ExpenseDto>>>
{
    public async Task<ApiResponse<PageDto<ExpenseDto>>> Handle(GetExpensesQuery request, CancellationToken cancellationToken)
    {
        var filter = new ExpenseFilter(request.From, request.To, request.CategoryId, request.Page, request.PageSize);
        return ApiResponse<PageDto<ExpenseDto>>.Success(await money.GetExpensesAsync(currentUser.RequiredId(), filter, cancellationToken), Messages.Done);
    }
}
