using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Money;
using Meezan.Application.V1.Money.Helpers;
using Meezan.Domain.Money;

namespace Meezan.Application.V1.Money.Commands.AddPayment;

/// <summary>The same clientId again changes nothing and answers with the saved payment.</summary>
public sealed class AddPaymentCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<AddPaymentCommand, ApiResponse<MoneyWriteResultDto>>
{
    public async Task<ApiResponse<MoneyWriteResultDto>> Handle(AddPaymentCommand request, CancellationToken cancellationToken)
    {
        var (body, userId, today, now) = (request.Body, currentUser.RequiredId(), time.CairoToday(), time.UtcNow());
        var destination = body.Destination ?? PaymentDestination.Keep;
        var response = ApiResponse<MoneyWriteResultDto>.Failure(Messages.PaymentNoDebt);

        await work.ExecuteInTransactionAsync(async token =>
        {
            var before = await work.Money.GetPictureAsync(userId, today, token);
            var payment = await work.Money.GetPaymentByClientIdAsync(userId, body.ClientId, token);
            if (payment is null)
            {
                var startsMonth = Payments.StartsMonth(body.Kind, body.On, before.Facts);
                payment = Payment.Create(userId, body.ClientId, body.Kind, body.Amount, body.On, startsMonth, destination, now);
                if (destination == PaymentDestination.Debt && !await Payments.PayBorrowedAsync(work, payment, token)) return;
                if (startsMonth) await Payments.StartMonthAsync(work, before.Facts, payment, body.Leftover, token);
                if (destination == PaymentDestination.Savings) await Payments.MoveToSavingsAsync(work, payment, token);
                work.Money.Add(payment);
                await work.SaveChangesAsync(token);
            }

            var message = payment.StartsPeriod ? Messages.PaymentStartedMonth : Messages.Get(payment.Destination switch
            {
                PaymentDestination.Savings => nameof(Messages.PaymentToSavings),
                PaymentDestination.Debt => nameof(Messages.PaymentToDebt),
                _ => nameof(Messages.PaymentSaved),
            });
            response = ApiResponse<MoneyWriteResultDto>.Success(MoneyWrites.Result(before, await work.Money.GetPictureAsync(userId, today, token), payment.Id), message);
        }, cancellationToken);
        return response;
    }
}
