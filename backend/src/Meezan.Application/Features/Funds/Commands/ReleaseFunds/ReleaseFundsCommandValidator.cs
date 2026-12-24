using FluentValidation;
using Meezan.Application.Features.Funds.Common.Validation;

namespace Meezan.Application.Features.Funds.Commands.ReleaseFunds;

public sealed class ReleaseFundsCommandValidator : AbstractValidator<ReleaseFundsCommand>
{
    public ReleaseFundsCommandValidator() => RuleFor(x => x.Codes).IsFundCodes();
}
