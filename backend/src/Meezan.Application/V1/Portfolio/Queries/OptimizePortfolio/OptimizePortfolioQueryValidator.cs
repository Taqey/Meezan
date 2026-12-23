using FluentValidation;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Common.Validation;
using Meezan.Application.V1.Portfolio.Validation;

namespace Meezan.Application.V1.Portfolio.Queries.OptimizePortfolio;

public sealed class OptimizePortfolioQueryValidator : AbstractValidator<OptimizePortfolioQuery>
{
    public OptimizePortfolioQueryValidator()
    {
        RuleFor(x => x.Body.Tickers).IsPicks();
        RuleFor(x => x.Body.Amount).IsAmount();
        RuleFor(x => x.Body.CapPercent).InclusiveBetween(10, 100).WithMessage(_ => Messages.CapRule);
    }
}
