using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Money;
using Meezan.Application.V1.Money.Helpers;

namespace Meezan.Application.V1.Money.Commands.DeletePayment;

public sealed class DeletePaymentCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<DeletePaymentCommand, ApiResponse<MoneyWriteResultDto>>
{
    public async Task<ApiResponse<MoneyWriteResultDto>> Handle(DeletePaymentCommand request, CancellationToken cancellationToken)
    {
        var (userId, today) = (currentUser.RequiredId(), time.CairoToday());
        var response = ApiResponse<MoneyWriteResultDto>.NotFound(Messages.NotFound);

        await work.ExecuteInTransactionAsync(async token =>
        {
            if (await work.Money.GetPaymentAsync(userId, request.Id, token) is not { } payment) return;
            if ((await work.Money.GetLatestPaymentAsync(userId, token))?.Id != payment.Id)
            {
                response = ApiResponse<MoneyWriteResultDto>.Conflict(Messages.PaymentNotLatest);
                return;
            }

            var before = await work.Money.GetPictureAsync(userId, today, token);
            await Payments.UndoAsync(work, payment, token);
            await work.SaveChangesAsync(token);
            response = ApiResponse<MoneyWriteResultDto>.Success(MoneyWrites.Result(before, await work.Money.GetPictureAsync(userId, today, token)), Messages.Undone);
        }, cancellationToken);
        return response;
    }
}
