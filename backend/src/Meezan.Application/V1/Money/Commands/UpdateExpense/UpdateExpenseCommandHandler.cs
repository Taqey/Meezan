using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Money;
using Meezan.Application.V1.Money.Helpers;

namespace Meezan.Application.V1.Money.Commands.UpdateExpense;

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
