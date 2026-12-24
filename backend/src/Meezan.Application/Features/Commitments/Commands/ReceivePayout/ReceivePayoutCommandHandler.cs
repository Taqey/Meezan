using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Money;
using Meezan.Application.Common.Text;
using Meezan.Domain.Entities.Money;

namespace Meezan.Application.Features.Commitments.Commands.ReceivePayout;

public sealed class ReceivePayoutCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<ReceivePayoutCommand, ApiResponse<MoneyWriteResultDto>>
{
    public async Task<ApiResponse<MoneyWriteResultDto>> Handle(ReceivePayoutCommand request, CancellationToken cancellationToken)
    {
        var (userId, today, now) = (currentUser.RequiredId(), time.CairoToday(), time.UtcNow());
        if (await work.Commitments.GetAsync(userId, request.Id, cancellationToken) is not { } gameya) return ApiResponse<MoneyWriteResultDto>.NotFound(Messages.NotFound);

        var before = await work.Money.GetPictureAsync(userId, today, cancellationToken);
        if (before.Commitments.FirstOrDefault(c => c.Fact.Id == gameya.Id) is not { CanReceivePayout: true, Fact.Gameya: { } terms }) return ApiResponse<MoneyWriteResultDto>.Conflict(Messages.PayoutNotYet);

        var cash = await work.Savings.GetCashAccountAsync(userId, now, cancellationToken);
        cash.Change(terms.Payout, now);
        gameya.ReceivePayout(today);
        var movement = SavingsMovement.FromPayout(cash, gameya, terms.Payout, today, now);
        work.Savings.Add(movement);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<MoneyWriteResultDto>.Success(MoneyWrites.Result(before, await work.Money.GetPictureAsync(userId, today, cancellationToken), movement.Id), Messages.MovedToSavings);
    }
}
