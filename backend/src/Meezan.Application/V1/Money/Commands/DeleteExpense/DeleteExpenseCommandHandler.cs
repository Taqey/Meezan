using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Money;
using Meezan.Application.V1.Money.Helpers;

namespace Meezan.Application.V1.Money.Commands.DeleteExpense;

public sealed class DeleteExpenseCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<DeleteExpenseCommand, ApiResponse<MoneyWriteResultDto>>
{
    public async Task<ApiResponse<MoneyWriteResultDto>> Handle(DeleteExpenseCommand request, CancellationToken cancellationToken)
    {
        var (userId, today) = (currentUser.RequiredId(), time.CairoToday());
        if (await work.Money.GetExpenseAsync(userId, request.Id, cancellationToken) is not { } expense) return ApiResponse<MoneyWriteResultDto>.NotFound(Messages.NotFound);

        var before = await work.Money.GetPictureAsync(userId, today, cancellationToken);
        work.Money.Remove(expense);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<MoneyWriteResultDto>.Success(MoneyWrites.Result(before, await work.Money.GetPictureAsync(userId, today, cancellationToken)), Messages.Deleted);
    }
}
