using FluentValidation;

namespace Meezan.Application.Features.Stocks.Queries.GetStock;

public class GetStockQueryValidator : AbstractValidator<GetStockQuery>
{
    public GetStockQueryValidator()
    {
        RuleFor(x => x.Ticker)
            .NotEmpty().WithMessage("Ticker is required.")
            .MaximumLength(20);
    }
}
