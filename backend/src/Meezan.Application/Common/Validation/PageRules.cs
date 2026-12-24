using FluentValidation;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Common.Validation;

public static class PageRules
{
    public const int MaxPageSize = 50;
    private const int MaxPage = 100_000;

    public static IRuleBuilderOptions<T, int> IsPage<T>(this IRuleBuilder<T, int> rule) => rule.InclusiveBetween(1, MaxPage).WithMessage(_ => Messages.PageRule);

    public static IRuleBuilderOptions<T, int> IsPageSize<T>(this IRuleBuilder<T, int> rule) => rule.InclusiveBetween(1, MaxPageSize).WithMessage(_ => Messages.PageRule);
}
