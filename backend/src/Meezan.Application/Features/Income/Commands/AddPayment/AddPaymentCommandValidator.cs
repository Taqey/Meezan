using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Common.Validation;
using Meezan.Application.Features.Income.Common.Helpers;
using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Income.Commands.AddPayment;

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
