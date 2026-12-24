using FluentValidation;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Admin.Funds.Validation;

public static class FundCategoryRules
{
    private const int MaxCodes = 200;

    public static IRuleBuilderOptions<T, string> IsCategoryName<T>(this IRuleBuilder<T, string> rule) => rule
        .NotEmpty().WithMessage(_ => Messages.CategoryNamesRule)
        .MaximumLength(100).WithMessage(_ => Messages.CategoryNamesRule);

    public static IRuleBuilderOptions<T, int> IsSortOrder<T>(this IRuleBuilder<T, int> rule) => rule.InclusiveBetween(0, 1000).WithMessage(_ => Messages.InvalidRequest);

    public static IRuleBuilderOptions<T, IReadOnlyList<string>> IsFundCodes<T>(this IRuleBuilder<T, IReadOnlyList<string>> rule) => rule
        .Must(codes => codes is { Count: > 0 and <= MaxCodes } && codes.All(c => c is { Length: > 0 and <= 16 })).WithMessage(_ => Messages.FundCodesRule);
}
