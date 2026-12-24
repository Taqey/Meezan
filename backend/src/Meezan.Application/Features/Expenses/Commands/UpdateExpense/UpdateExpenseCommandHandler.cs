using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Money;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Expenses.Commands.UpdateExpense;

public sealed class UpdateExpenseCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<UpdateExpenseCommand, ApiResponse<MoneyWriteResultDto>>
{
    public async Task<ApiResponse<MoneyWriteResultDto>> Handle(UpdateExpenseCommand request, CancellationToken cancellationToken)
    {
        var (body, userId, today) = (request.Body, currentUser.RequiredId(), time.CairoToday());
        if (await work.Money.GetExpenseAsync(userId, request.Id, cancellationToken) is not { } expense) return ApiResponse<MoneyWriteResultDto>.NotFound(Messages.NotFound);
        if ((await work.Money.GetEssentialFlagsAsync([body.CategoryId], cancellationToken)).Count == 0) return ApiResponse<MoneyWriteResultDto>.Failure(Messages.CategoryUnknown);

        var before = await work.Money.GetPictureAsync(userId, today, cancellationToken);
        expense.Edit(body.CategoryId, body.Amount, body.On, body.Note, time.UtcNow());
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<MoneyWriteResultDto>.Success(MoneyWrites.Result(before, await work.Money.GetPictureAsync(userId, today, cancellationToken), expense.Id), Messages.Saved);
    }
}
