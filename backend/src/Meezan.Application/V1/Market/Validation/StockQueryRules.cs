using FluentValidation;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Market.Validation;

public static class StockQueryRules
{
    public const int MaxText = 60;

    public static IRuleBuilderOptions<T, string?> IsSearch<T>(this IRuleBuilder<T, string?> rule) => rule.MaximumLength(MaxText).WithMessage(_ => Messages.SearchRule);
}
