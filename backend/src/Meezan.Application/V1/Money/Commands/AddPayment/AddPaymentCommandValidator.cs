using FluentValidation;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Common.Validation;
using Meezan.Application.V1.Money.Helpers;
using Meezan.Domain.Money;

namespace Meezan.Application.V1.Money.Commands.AddPayment;

public sealed class AddPaymentCommandValidator : AbstractValidator<AddPaymentCommand>
{
    public AddPaymentCommandValidator(TimeProvider time)
    {
        RuleFor(x => x.Body.ClientId).IsClientId();
        RuleFor(x => x.Body.Amount).IsAmount();
        RuleFor(x => x.Body.On).IsPastDay(time);
        RuleFor(x => x.Body.Kind).IsInEnum().WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Body.Destination).IsInEnum().WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Body.Leftover).IsInEnum().WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Body.Destination).Must(d => d is null or PaymentDestination.Keep).When(x => Payments.CanStartMonth(x.Body.Kind)).WithMessage(_ => Messages.PaymentDestinationRule);
    }
}
