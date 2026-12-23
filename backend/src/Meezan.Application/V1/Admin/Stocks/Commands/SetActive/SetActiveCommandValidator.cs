using FluentValidation;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Admin.Common.Text;

namespace Meezan.Application.V1.Admin.Stocks.Commands.SetActive;

public sealed class SetActiveCommandValidator : AbstractValidator<SetActiveCommand>
{
    public SetActiveCommandValidator() =>
        RuleFor(x => x.Body.Tickers).Must(x => x is { Count: > 0 and <= AdminRules.MaxTickers }).WithMessage(_ => AdminMessages.TickersRule);
}
