using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Money;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Savings.Common.Dtos;
using Meezan.Application.Features.Savings.Common.Helpers;

namespace Meezan.Application.Features.Savings.Commands.Cover;

public sealed class CoverCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<CoverCommand, ApiResponse<MoneyWriteResultDto>>
{
    public async Task<ApiResponse<MoneyWriteResultDto>> Handle(CoverCommand request, CancellationToken cancellationToken)
    {
        var (body, userId, today, now) = (request.Body, currentUser.RequiredId(), time.CairoToday(), time.UtcNow());
        var before = await work.Money.GetPictureAsync(userId, today, cancellationToken);
        var movement = body.From switch
        {
            CoverSource.Emergency => await CoverMovements.FromEmergencyAsync(work, userId, body, today, now, cancellationToken),
            CoverSource.Savings => await CoverMovements.FromSavingsAsync(work, userId, body, today, now, cancellationToken),
            CoverSource.Reserve => await CoverMovements.FromReserveAsync(work, before, userId, body, now, cancellationToken),
            _ => CoverMovements.Borrow(work, userId, body, before.Period.Start, today, now),
        };
        if (movement is null) return ApiResponse<MoneyWriteResultDto>.Failure(Messages.NotEnoughSaved, ErrorType.Unprocessable);

        work.Savings.Add(movement);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<MoneyWriteResultDto>.Success(MoneyWrites.Result(before, await work.Money.GetPictureAsync(userId, today, cancellationToken), movement.Id), Messages.Covered);
    }
}
