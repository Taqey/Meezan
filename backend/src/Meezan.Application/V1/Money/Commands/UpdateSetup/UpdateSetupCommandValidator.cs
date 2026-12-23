using FluentValidation;
using Meezan.Application.V1.Common.Validation;

namespace Meezan.Application.V1.Money.Commands.UpdateSetup;

public sealed class UpdateSetupCommandValidator : AbstractValidator<UpdateSetupCommand>
{
    public UpdateSetupCommandValidator()
    {
        RuleFor(x => x.Body.UsualIncome!.Value).IsAmount().When(x => x.Body.UsualIncome is not null);
        RuleFor(x => x.Body.Essentials).IsAmountOrZero();
        When(x => x.Body.Payday is not null, () =>
        {
            RuleFor(x => x.Body.Payday!.FromDay).IsDayOfMonth();
            RuleFor(x => x.Body.Payday!.ToDay).IsDayOfMonth();
        });
    }
}
