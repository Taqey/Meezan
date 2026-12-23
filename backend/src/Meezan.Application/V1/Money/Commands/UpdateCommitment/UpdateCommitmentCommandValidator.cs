using FluentValidation;
using Meezan.Application.V1.Money.Validation;

namespace Meezan.Application.V1.Money.Commands.UpdateCommitment;

public sealed class UpdateCommitmentCommandValidator : AbstractValidator<UpdateCommitmentCommand>
{
    public UpdateCommitmentCommandValidator() => RuleFor(x => x.Body).SetValidator(new CommitmentBodyValidator());
}
