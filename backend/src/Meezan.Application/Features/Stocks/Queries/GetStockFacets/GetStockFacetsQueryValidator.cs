using FluentValidation;
using Meezan.Application.Features.Stocks.Common.Validation;

namespace Meezan.Application.Features.Stocks.Queries.GetStockFacets;

public sealed class GetStockFacetsQueryValidator : AbstractValidator<GetStockFacetsQuery>
{
    public GetStockFacetsQueryValidator() => RuleFor(x => x.Query.Q).IsSearch();
}
