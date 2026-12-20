using FluentValidation;

namespace Meezan.Application.Features.Stocks.Queries.GetStockSupportResistance;

public class GetStockSupportResistanceQueryValidator : AbstractValidator<GetStockSupportResistanceQuery>
{
    public GetStockSupportResistanceQueryValidator()
    {
        RuleFor(x => x.Ticker)
            .NotEmpty().WithMessage("Ticker is required.")
            .MaximumLength(20);
    }
}
