using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Money;
using Meezan.Application.V1.Money.Helpers;
using Meezan.Domain.Money;

namespace Meezan.Application.V1.Money.Commands.ReceivePayout;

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
