using FluentValidation;
using Meezan.Application.Features.Portfolio.Common.Validation;

namespace Meezan.Application.Features.Portfolio.Queries.RankStocks;

public sealed class RankStocksQueryValidator : AbstractValidator<RankStocksQuery>
{
    public RankStocksQueryValidator() => RuleFor(x => x.Body.Tickers).IsPicks();
}
