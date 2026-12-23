using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Money;
using Meezan.Application.V1.Money.Helpers;
using Meezan.Domain.Money;

namespace Meezan.Application.V1.Money.Commands.TransferToSavings;

public sealed class TransferToSavingsCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<TransferToSavingsCommand, ApiResponse<MoneyWriteResultDto>>
{
    public async Task<ApiResponse<MoneyWriteResultDto>> Handle(TransferToSavingsCommand request, CancellationToken cancellationToken)
    {
        var (userId, today, now) = (currentUser.RequiredId(), time.CairoToday(), time.UtcNow());
        var before = await work.Money.GetPictureAsync(userId, today, cancellationToken);
        var cash = await work.Savings.GetCashAccountAsync(userId, now, cancellationToken);
        cash.Change(request.Body.Amount, now);
        var movement = SavingsMovement.Transfer(cash, request.Body.Amount, today, now);
        work.Savings.Add(movement);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<MoneyWriteResultDto>.Success(MoneyWrites.Result(before, await work.Money.GetPictureAsync(userId, today, cancellationToken), movement.Id), Messages.MovedToSavings);
    }
}
