using FluentValidation;
using Meezan.Application.V1.Admin.Funds.Validation;

namespace Meezan.Application.V1.Admin.Funds.Commands.AssignFunds;

public sealed class AssignFundsCommandValidator : AbstractValidator<AssignFundsCommand>
{
    public AssignFundsCommandValidator() => RuleFor(x => x.Codes).IsFundCodes();
}
