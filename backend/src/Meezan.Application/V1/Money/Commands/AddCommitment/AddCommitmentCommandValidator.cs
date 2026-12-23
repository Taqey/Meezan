using FluentValidation;
using Meezan.Application.V1.Money.Validation;

namespace Meezan.Application.V1.Money.Commands.AddCommitment;

public sealed class AddCommitmentCommandValidator : AbstractValidator<AddCommitmentCommand>
{
    public AddCommitmentCommandValidator() => RuleFor(x => x.Body).SetValidator(new CommitmentBodyValidator());
}
