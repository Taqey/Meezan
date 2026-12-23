using FluentValidation;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Common.Validation;

namespace Meezan.Application.V1.Assistant.Commands.AddPurchase;

public sealed class AddPurchaseCommandValidator : AbstractValidator<AddPurchaseCommand>
{
    public AddPurchaseCommandValidator(TimeProvider time)
    {
        RuleFor(x => x.Body.Bucket).IsInEnum().WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Body.Amount).IsAmount();
        RuleFor(x => x.Body.On).IsPastDay(time);
    }
}
