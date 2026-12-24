using FluentValidation;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.Commitments.Commands.PayCommitment;

public sealed class PayCommitmentCommandValidator : AbstractValidator<PayCommitmentCommand>
{
    public PayCommitmentCommandValidator() => RuleFor(x => x.Amount!.Value).IsAmount().When(x => x.Amount is not null);
}
