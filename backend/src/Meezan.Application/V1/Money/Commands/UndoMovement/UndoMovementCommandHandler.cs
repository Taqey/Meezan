using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Money;
using Meezan.Application.V1.Money.Helpers;

namespace Meezan.Application.V1.Money.Commands.UndoMovement;

public sealed class UndoMovementCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<UndoMovementCommand, ApiResponse<MoneyWriteResultDto>>
{
    public async Task<ApiResponse<MoneyWriteResultDto>> Handle(UndoMovementCommand request, CancellationToken cancellationToken)
    {
        var (userId, today, now) = (currentUser.RequiredId(), time.CairoToday(), time.UtcNow());
        if (await work.Savings.GetMovementAsync(userId, request.Id, cancellationToken) is not { } movement) return ApiResponse<MoneyWriteResultDto>.NotFound(Messages.NotFound);

        var before = await work.Money.GetPictureAsync(userId, today, cancellationToken);
        if (!await MovementUndo.TryAsync(work, movement, before.Period.Start, now, cancellationToken)) return ApiResponse<MoneyWriteResultDto>.Conflict(Messages.CannotUndo);

        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<MoneyWriteResultDto>.Success(MoneyWrites.Result(before, await work.Money.GetPictureAsync(userId, today, cancellationToken)), Messages.Undone);
    }
}
