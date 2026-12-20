using FluentValidation;

namespace Meezan.Application.Features.Stocks.Queries.GetStocks;

public class GetStocksQueryValidator : AbstractValidator<GetStocksQuery>
{
    public GetStocksQueryValidator()
    {
    }
}
