using FluentValidation;
using Meezan.Application.V1.Market.Validation;

namespace Meezan.Application.V1.Market.Queries.GetStockFacets;

public sealed class GetStockFacetsQueryValidator : AbstractValidator<GetStockFacetsQuery>
{
    public GetStockFacetsQueryValidator() => RuleFor(x => x.Query.Q).IsSearch();
}
