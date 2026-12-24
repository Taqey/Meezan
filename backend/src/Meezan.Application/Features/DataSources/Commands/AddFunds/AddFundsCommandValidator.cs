using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.DataSources.Common.Helpers;

namespace Meezan.Application.Features.DataSources.Commands.AddFunds;

public sealed class AddFundsCommandValidator : AbstractValidator<AddFundsCommand>
{
    public AddFundsCommandValidator() => RuleFor(x => x.Codes).Must(codes => codes is { Count: > 0 and <= FundsAtOnce.Most }).WithMessage(_ => Messages.FewFundsRule);
}
