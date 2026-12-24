using FluentValidation;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Stocks.Common.Validation;

public static class StockQueryRules
{
    public const int MaxText = 60;

    public static IRuleBuilderOptions<T, string?> IsSearch<T>(this IRuleBuilder<T, string?> rule) => rule.MaximumLength(MaxText).WithMessage(_ => Messages.SearchRule);
}
