using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Money;
using Meezan.Application.Common.Text;
using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Commitments.Commands.UndoSetAside;

public sealed class UndoSetAsideCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<UndoSetAsideCommand, ApiResponse<MoneyWriteResultDto>>
{
    public async Task<ApiResponse<MoneyWriteResultDto>> Handle(UndoSetAsideCommand request, CancellationToken cancellationToken)
    {
        var (userId, today) = (currentUser.RequiredId(), time.CairoToday());
        if (await work.Commitments.GetAsync(userId, request.Id, cancellationToken) is not { } commitment) return ApiResponse<MoneyWriteResultDto>.NotFound(Messages.NotFound);
        var picture = await work.Money.GetPictureAsync(userId, today, cancellationToken);
        var share = await work.Commitments.GetLatestPaymentAsync(userId, commitment.Id, CommitmentPaymentKind.Reserved, cancellationToken);
        if (share is null || share.PaidOn < picture.Period.Start) return ApiResponse<MoneyWriteResultDto>.Conflict(Messages.NothingToSetAside);
        work.Commitments.Remove(share);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<MoneyWriteResultDto>.Success(MoneyWrites.Result(picture, picture), Messages.Undone);
    }
}
