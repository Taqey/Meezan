using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Common.Validation;
using Meezan.Application.Features.Portfolio.Common.Validation;

namespace Meezan.Application.Features.Portfolio.Queries.OptimizePortfolio;

public sealed class OptimizePortfolioQueryValidator : AbstractValidator<OptimizePortfolioQuery>
{
    public OptimizePortfolioQueryValidator()
    {
        RuleFor(x => x.Body.Tickers).IsPicks();
        RuleFor(x => x.Body.Amount).IsAmount();
        RuleFor(x => x.Body.CapPercent).InclusiveBetween(10, 100).WithMessage(_ => Messages.CapRule);
    }
}
