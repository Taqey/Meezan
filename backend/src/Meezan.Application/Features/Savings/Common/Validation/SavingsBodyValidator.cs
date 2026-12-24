using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Common.Validation;
using Meezan.Application.Features.Savings.Common.Dtos;
using Meezan.Application.Features.Savings.Common.Helpers;

namespace Meezan.Application.Features.Savings.Common.Validation;

public sealed class SavingsBodyValidator : AbstractValidator<SavingsBody>
{
    public SavingsBodyValidator()
    {
        RuleFor(x => x.Kind).IsInEnum().WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Amount).IsAmountOrZero();
        RuleFor(x => x.Place).Must(SavingsPlaces.IsKnown).WithMessage(_ => Messages.PlaceRule);
    }
}
