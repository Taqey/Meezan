using FluentValidation;
using Meezan.Application.Features.Savings.Common.Validation;

namespace Meezan.Application.Features.Savings.Commands.UpdateSavings;

public sealed class UpdateSavingsCommandValidator : AbstractValidator<UpdateSavingsCommand>
{
    public UpdateSavingsCommandValidator() => RuleFor(x => x.Body).SetValidator(new SavingsBodyValidator());
}
