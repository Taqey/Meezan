using FluentValidation;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Market.Queries.Search;

public sealed class SearchQueryValidator : AbstractValidator<SearchQuery>
{
    public SearchQueryValidator() => RuleFor(x => x.Text).NotEmpty().WithMessage(_ => Messages.SearchRule).MaximumLength(60).WithMessage(_ => Messages.SearchRule);
}
