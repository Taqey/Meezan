using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Money;
using Meezan.Application.Common.Text;
using Meezan.Domain.Entities.Money;

namespace Meezan.Application.Features.Savings.Commands.MoveEmergency;

public sealed class MoveEmergencyCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<MoveEmergencyCommand, ApiResponse<MoneyWriteResultDto>>
{
    public async Task<ApiResponse<MoneyWriteResultDto>> Handle(MoveEmergencyCommand request, CancellationToken cancellationToken)
    {
        var (body, userId, today, now) = (request.Body, currentUser.RequiredId(), time.CairoToday(), time.UtcNow());
        var account = body.SavingsId is { } id ? await work.Savings.GetAsync(userId, id, cancellationToken) : await work.Savings.GetCashAccountAsync(userId, now, cancellationToken);
        if (account is null) return ApiResponse<MoneyWriteResultDto>.NotFound(Messages.NotFound);

        var fund = await work.Savings.GetEmergencyAccountAsync(userId, now, cancellationToken);
        var intoFund = body.Way == EmergencyMoveWay.In ? body.Amount : -body.Amount;
        if (account.Amount < intoFund || fund.Amount < -intoFund) return ApiResponse<MoneyWriteResultDto>.Failure(Messages.NotEnoughSaved, ErrorType.Unprocessable);

        var before = await work.Money.GetPictureAsync(userId, today, cancellationToken);
        fund.Change(intoFund, now);
        account.Change(-intoFund, now);
        var movement = SavingsMovement.Shift(account, intoFund, today, now);
        work.Savings.Add(movement);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<MoneyWriteResultDto>.Success(MoneyWrites.Result(before, await work.Money.GetPictureAsync(userId, today, cancellationToken), movement.Id), Messages.Saved);
    }
}
