using FluentValidation;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Admin.Text;

namespace Meezan.Application.Features.Stocks.Commands.SetActive;

public sealed class SetActiveCommandValidator : AbstractValidator<SetActiveCommand>
{
    public SetActiveCommandValidator() =>
        RuleFor(x => x.Body.Tickers).Must(x => x is { Count: > 0 and <= AdminRules.MaxTickers }).WithMessage(_ => AdminMessages.TickersRule);
}
