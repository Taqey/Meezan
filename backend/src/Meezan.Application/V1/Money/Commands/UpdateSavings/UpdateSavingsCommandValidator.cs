using FluentValidation;
using Meezan.Application.V1.Money.Validation;

namespace Meezan.Application.V1.Money.Commands.UpdateSavings;

public sealed class UpdateSavingsCommandValidator : AbstractValidator<UpdateSavingsCommand>
{
    public UpdateSavingsCommandValidator() => RuleFor(x => x.Body).SetValidator(new SavingsBodyValidator());
}
