using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Money;
using Meezan.Application.V1.Money.Helpers;
using Meezan.Domain.Money;

namespace Meezan.Application.V1.Money.Commands.AddExpense;

/// <summary>The same clientId again changes nothing and answers with the saved expense.</summary>
public sealed class AddExpenseCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<AddExpenseCommand, ApiResponse<MoneyWriteResultDto>>
{
    public async Task<ApiResponse<MoneyWriteResultDto>> Handle(AddExpenseCommand request, CancellationToken cancellationToken)
    {
        var (body, userId, today) = (request.Body, currentUser.RequiredId(), time.CairoToday());
        if ((await work.Money.GetEssentialFlagsAsync([body.CategoryId], cancellationToken)).Count == 0) return ApiResponse<MoneyWriteResultDto>.Failure(Messages.CategoryUnknown);

        MoneyWriteResultDto? result = null;
        await work.ExecuteOnceAsync(async token =>
        {
            var before = await work.Money.GetPictureAsync(userId, today, token);
            if (await work.Money.GetExpensesByClientIdsAsync(userId, [body.ClientId], token) is [var saved])
            {
                // Read again: the first copy may have saved it after the picture above was taken.
                var now = await work.Money.GetPictureAsync(userId, today, token);
                result = MoneyWrites.Result(now, now, saved.Id);
                return;
            }

            var expense = Expense.Create(userId, body.ClientId, body.CategoryId, body.Amount, body.On, body.Note, time.UtcNow());
            work.Money.Add(expense);
            await work.SaveChangesAsync(token);
            result = MoneyWrites.Result(before, await work.Money.GetPictureAsync(userId, today, token), expense.Id);
        }, cancellationToken);
        return ApiResponse<MoneyWriteResultDto>.Success(result!, Messages.ExpenseSaved);
    }
}
