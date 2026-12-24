using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.Shariah.Queries.CalculatePurification;

public sealed class CalculatePurificationQueryValidator : AbstractValidator<CalculatePurificationQuery>
{
    public CalculatePurificationQueryValidator()
    {
        RuleFor(x => x.Body.Ticker).NotEmpty().WithMessage(_ => Messages.PurificationRule);
        RuleFor(x => x.Body.Method).IsInEnum().WithMessage(_ => Messages.PurificationRule);
        RuleFor(x => x.Body.Dividends).IsAmountOrZero();
        RuleFor(x => x.Body.CapitalGain).InclusiveBetween(-ValidationRules.MaxAmount, ValidationRules.MaxAmount).WithMessage(_ => Messages.PurificationRule);
        RuleFor(x => x.Body.Shares).InclusiveBetween(0, 1_000_000_000).WithMessage(_ => Messages.PurificationRule);
        RuleFor(x => x.Body.DaysHeld).InclusiveBetween(0, 100_000).WithMessage(_ => Messages.PurificationRule);
    }
}
