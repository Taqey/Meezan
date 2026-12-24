using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Money;
using Meezan.Application.Common.Text;
using Meezan.Domain.Entities.Money;

namespace Meezan.Application.Features.Savings.Commands.TransferToEmergency;

public sealed class TransferToEmergencyCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<TransferToEmergencyCommand, ApiResponse<MoneyWriteResultDto>>
{
    public async Task<ApiResponse<MoneyWriteResultDto>> Handle(TransferToEmergencyCommand request, CancellationToken cancellationToken)
    {
        var (userId, today, now) = (currentUser.RequiredId(), time.CairoToday(), time.UtcNow());
        var before = await work.Money.GetPictureAsync(userId, today, cancellationToken);
        var fund = await work.Savings.GetEmergencyAccountAsync(userId, now, cancellationToken);
        fund.Change(request.Body.Amount, now);
        var movement = SavingsMovement.Transfer(fund, request.Body.Amount, today, now);
        work.Savings.Add(movement);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<MoneyWriteResultDto>.Success(MoneyWrites.Result(before, await work.Money.GetPictureAsync(userId, today, cancellationToken), movement.Id), Messages.MovedToEmergency);
    }
}
