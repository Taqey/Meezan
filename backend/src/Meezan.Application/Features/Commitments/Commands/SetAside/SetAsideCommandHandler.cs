using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Money;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Commitments.Common.Helpers;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Commitments.Commands.SetAside;

public sealed class SetAsideCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<SetAsideCommand, ApiResponse<MoneyWriteResultDto>>
{
    public async Task<ApiResponse<MoneyWriteResultDto>> Handle(SetAsideCommand request, CancellationToken cancellationToken)
    {
        var (userId, today) = (currentUser.RequiredId(), time.CairoToday());
        if (await work.Commitments.GetAsync(userId, request.Id, cancellationToken) is not { } commitment) return ApiResponse<MoneyWriteResultDto>.NotFound(Messages.NotFound);
        var picture = await work.Money.GetPictureAsync(userId, today, cancellationToken);
        if (picture.Tasks(CommitmentNames.Of).FirstOrDefault(t => t.CommitmentId == commitment.Id) is not { Kind: MonthTaskKind.SetAside } task) return ApiResponse<MoneyWriteResultDto>.Conflict(Messages.NothingToSetAside);
        if (!task.IsDone)
        {
            work.Commitments.Add(CommitmentPayment.Create(commitment, CommitmentPaymentKind.Reserved, task.Amount, today, time.UtcNow()));
            await work.SaveChangesAsync(cancellationToken);
        }

        return ApiResponse<MoneyWriteResultDto>.Success(MoneyWrites.Result(picture, picture), Messages.SetAside);
    }
}
