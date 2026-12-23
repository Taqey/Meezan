using FluentValidation;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Common.Validation;
using Meezan.Application.V1.Contracts.Money;
using Meezan.Application.V1.Money.Helpers;

namespace Meezan.Application.V1.Money.Validation;

public sealed class SavingsBodyValidator : AbstractValidator<SavingsBody>
{
    public SavingsBodyValidator()
    {
        RuleFor(x => x.Kind).IsInEnum().WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Amount).IsAmountOrZero();
        RuleFor(x => x.Place).Must(SavingsPlaces.IsKnown).WithMessage(_ => Messages.PlaceRule);
    }
}
