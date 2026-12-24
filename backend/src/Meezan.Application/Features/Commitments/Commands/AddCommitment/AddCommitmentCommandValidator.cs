using FluentValidation;
using Meezan.Application.Features.Commitments.Common.Validation;

namespace Meezan.Application.Features.Commitments.Commands.AddCommitment;

public sealed class AddCommitmentCommandValidator : AbstractValidator<AddCommitmentCommand>
{
    public AddCommitmentCommandValidator() => RuleFor(x => x.Body).SetValidator(new CommitmentBodyValidator());
}
