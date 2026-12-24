using FluentValidation;
using Meezan.Application.Features.Commitments.Common.Validation;

namespace Meezan.Application.Features.Commitments.Commands.UpdateCommitment;

public sealed class UpdateCommitmentCommandValidator : AbstractValidator<UpdateCommitmentCommand>
{
    public UpdateCommitmentCommandValidator() => RuleFor(x => x.Body).SetValidator(new CommitmentBodyValidator());
}
