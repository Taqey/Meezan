using FluentValidation;
using Meezan.Application.Features.Savings.Common.Validation;

namespace Meezan.Application.Features.Savings.Commands.AddSavings;

public sealed class AddSavingsCommandValidator : AbstractValidator<AddSavingsCommand>
{
    public AddSavingsCommandValidator() => RuleFor(x => x.Body).SetValidator(new SavingsBodyValidator());
}
