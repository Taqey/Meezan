using FluentValidation;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Market.Queries.Search;

public sealed class SearchQueryValidator : AbstractValidator<SearchQuery>
{
    public SearchQueryValidator() => RuleFor(x => x.Text).NotEmpty().WithMessage(_ => Messages.SearchRule).MaximumLength(60).WithMessage(_ => Messages.SearchRule);
}
