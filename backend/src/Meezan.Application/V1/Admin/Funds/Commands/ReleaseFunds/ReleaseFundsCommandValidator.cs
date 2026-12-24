using FluentValidation;
using Meezan.Application.V1.Admin.Funds.Validation;

namespace Meezan.Application.V1.Admin.Funds.Commands.ReleaseFunds;

public sealed class ReleaseFundsCommandValidator : AbstractValidator<ReleaseFundsCommand>
{
    public ReleaseFundsCommandValidator() => RuleFor(x => x.Codes).IsFundCodes();
}
