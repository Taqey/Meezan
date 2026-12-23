using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Common.Results;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Money;
using Meezan.Application.V1.Money.Helpers;

namespace Meezan.Application.V1.Money.Commands.Cover;

public sealed class CoverCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<CoverCommand, ApiResponse<MoneyWriteResultDto>>
{
    public async Task<ApiResponse<MoneyWriteResultDto>> Handle(CoverCommand request, CancellationToken cancellationToken)
    {
        var (body, userId, today, now) = (request.Body, currentUser.RequiredId(), time.CairoToday(), time.UtcNow());
        var before = await work.Money.GetPictureAsync(userId, today, cancellationToken);
        var movement = body.From switch
        {
            CoverSource.Savings => await CoverMovements.FromSavingsAsync(work, userId, body, today, now, cancellationToken),
            CoverSource.Reserve => await CoverMovements.FromReserveAsync(work, before, userId, body, now, cancellationToken),
            _ => CoverMovements.Borrow(work, userId, body.Amount, before.Period.Start, today, now),
        };
        if (movement is null) return ApiResponse<MoneyWriteResultDto>.Failure(Messages.NotEnoughSaved, ErrorType.Unprocessable);

        work.Savings.Add(movement);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<MoneyWriteResultDto>.Success(MoneyWrites.Result(before, await work.Money.GetPictureAsync(userId, today, cancellationToken), movement.Id), Messages.Covered);
    }
}
