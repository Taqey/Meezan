using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Money;
using Meezan.Application.V1.Money.Helpers;
using Meezan.Domain.Money;

namespace Meezan.Application.V1.Money.Commands.AddExpenses;

/// <summary>All or nothing. A repeated batch adds only the rows that are missing.</summary>
public sealed class AddExpensesCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<AddExpensesCommand, ApiResponse<MoneyWriteResultDto>>
{
    public async Task<ApiResponse<MoneyWriteResultDto>> Handle(AddExpensesCommand request, CancellationToken cancellationToken)
    {
        var (rows, userId, today, now) = (request.Body.Expenses, currentUser.RequiredId(), time.CairoToday(), time.UtcNow());
        var known = await work.Money.GetEssentialFlagsAsync([.. rows.Select(e => e.CategoryId).Distinct()], cancellationToken);
        if (rows.Any(e => !known.ContainsKey(e.CategoryId))) return ApiResponse<MoneyWriteResultDto>.Failure(Messages.CategoryUnknown);

        MoneyWriteResultDto? result = null;
        await work.ExecuteOnceAsync(async token =>
        {
            var before = await work.Money.GetPictureAsync(userId, today, token);
            var saved = (await work.Money.GetExpensesByClientIdsAsync(userId, [.. rows.Select(e => e.ClientId)], token)).Select(e => e.ClientId).ToHashSet();
            foreach (var row in rows.Where(e => !saved.Contains(e.ClientId))) work.Money.Add(Expense.Create(userId, row.ClientId, row.CategoryId, row.Amount, row.On, row.Note, now));
            await work.SaveChangesAsync(token);
            result = MoneyWrites.Result(before, await work.Money.GetPictureAsync(userId, today, token));
        }, cancellationToken);
        return ApiResponse<MoneyWriteResultDto>.Success(result!, Messages.ExpenseSaved);
    }
}
