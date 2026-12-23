using FluentValidation;
using Meezan.Application.V1.Money.Validation;

namespace Meezan.Application.V1.Money.Commands.AddSavings;

public sealed class AddSavingsCommandValidator : AbstractValidator<AddSavingsCommand>
{
    public AddSavingsCommandValidator() => RuleFor(x => x.Body).SetValidator(new SavingsBodyValidator());
}
