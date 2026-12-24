using FluentValidation;
using Meezan.Application.Features.Funds.Common.Validation;

namespace Meezan.Application.Features.Funds.Commands.AssignFunds;

public sealed class AssignFundsCommandValidator : AbstractValidator<AssignFundsCommand>
{
    public AssignFundsCommandValidator() => RuleFor(x => x.Codes).IsFundCodes();
}
