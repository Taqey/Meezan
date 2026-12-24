using FluentValidation;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.Income.Commands.UpdateSetup;

public sealed class UpdateSetupCommandValidator : AbstractValidator<UpdateSetupCommand>
{
    public UpdateSetupCommandValidator()
    {
        RuleFor(x => x.Body.UsualIncome!.Value).IsAmount().When(x => x.Body.UsualIncome is not null);
        RuleFor(x => x.Body.Essentials!.Value).IsAmountOrZero().When(x => x.Body.Essentials is not null);
    }
}
